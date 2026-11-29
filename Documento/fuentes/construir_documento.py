"""
Construye el borrador del informe (Parte 1: modelo matemático y motor numérico).

Las ecuaciones se escriben en formato lineal UnicodeMath:
  ⟦eq⟧...   → ecuación en bloque (párrafo propio, numerada con #(n))
  ⟪...⟫     → ecuación en línea
y luego ecuaciones_word.ps1 las convierte en ecuaciones NATIVAS de Word
(editor de ecuaciones) y exporta el PDF.

Referencias cruzadas: [[eq:nombre]], [[fig:nombre]], [[tab:nombre]].
Uso:  python construir_documento.py   (genera ../borrador.docx)
"""
import os
import re
import numpy as np
from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_BREAK
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Pt, Cm, Inches, RGBColor

AQUI = os.path.dirname(os.path.abspath(__file__))
RAIZ = os.path.normpath(os.path.join(AQUI, ".."))
FIG = os.path.join(RAIZ, "figuras")
DATOS = os.path.join(RAIZ, "datos")

D1, D2, TIL = "̇", "̈", "̃"      # punto, doble punto, tilde (acentos)
FA = "⁡"                                    # aplicación de función (det⁡, max⁡)
def yd(i): return f"y{D1}_{i}"
def ydd(i): return f"y{D2}_{i}"
def vd(i): return f"v{D1}_{i}"
def m(s): return "⟪" + s + "⟫"                  # ecuación en línea

AZUL = RGBColor(0x1F, 0x38, 0x64)
GRIS = RGBColor(0x59, 0x59, 0x59)

# ---------------------------------------------------------------- datos del motor C#
ref = np.genfromtxt(os.path.join(DATOS, "caso_referencia.csv"), delimiter=",", names=True)
conv = np.genfromtxt(os.path.join(DATOS, "convergencia.csv"), delimiter=",", names=True)

def estad(y, t):
    i = int(np.argmax(np.abs(y)))
    return y.max(), y.min(), abs(y[i]), t[i]
EST = {k: estad(ref[k], ref["t"]) for k in ("y1", "y2", "y3")}

DELTA = [3, 26, 1567, 9484, 208360, 659000, 7800000]
POLOS = sorted(np.roots(DELTA), key=lambda z: (abs(z), z.imag))
POLOS = [z for z in POLOS if z.imag > 0]

def cien(x, dec=3):
    """Número en notación ×10^n para texto: 7.911×10⁻²."""
    if x == 0:
        return "0"
    e = int(np.floor(np.log10(abs(x))))
    sup = str.maketrans("-0123456789", "⁻⁰¹²³⁴⁵⁶⁷⁸⁹")
    return f"{x / 10**e:.{dec}f}×10{str(e).translate(sup)}"

# ---------------------------------------------------------------- bloques
BLOQUES = []
def H1(t): BLOQUES.append(("h1", t))
def H2(t): BLOQUES.append(("h2", t))
def P(t, **kw): BLOQUES.append(("p", t, kw))
def VIÑ(*items): BLOQUES.append(("bul", items))
def NUM(*items): BLOQUES.append(("num", items))
def EQ(t, et=None): BLOQUES.append(("eq", t, et))
def FIGURA(archivo, ancho, pie, et): BLOQUES.append(("fig", archivo, ancho, pie, et))
def TABLA(cab, filas, anchos, pie, et, alinear=None): BLOQUES.append(("tab", cab, filas, anchos, pie, et, alinear))
def CODIGO(t): BLOQUES.append(("code", t))
def SALTO(): BLOQUES.append(("brk",))


# =============================================================================
#                                 CONTENIDO
# =============================================================================
H1("1. Descripción del sistema")
H2("1.1 Esquema y elementos")
P("El sistema estudiado está formado por tres masas rígidas que se desplazan únicamente en dirección "
  "vertical, cuatro resortes lineales y tres amortiguadores viscosos lineales. La Figura [[fig:esquema]] "
  "muestra su disposición. Contra lo que sugiere una lectura rápida, **no es una cadena en serie** "
  f"techo–{m('m_1')}–{m('m_2')}–{m('m_3')}–piso: las masas {m('m_1')} y {m('m_2')} cuelgan del techo "
  f"en dos ramas independientes que se unen abajo en {m('m_3')}, la cual además está anclada al piso por "
  f"el resorte {m('k_3')}. Las masas {m('m_1')} y {m('m_2')} no se tocan entre sí; solo se comunican a "
  f"través de {m('m_3')}.")
FIGURA("fig_esquema.png", 3.9, f"Esquema del sistema mecánico. Las flechas {m('y_i')} indican el sentido "
       f"positivo de cada desplazamiento; la fuerza externa {m('F(t)')} actúa solo sobre {m('m_1')}.", "esquema")
TABLA(["Conexión", "Elementos", "Une", "Observación"],
      [["1", f"{m('k_1')} ∥ {m('b_1')}", f"Techo ↔ {m('m_1')}", "Resorte y amortiguador en paralelo"],
       ["2", f"{m('k_4')} ∥ {m('b_2')}", f"Techo ↔ {m('m_2')}", "Resorte y amortiguador en paralelo"],
       ["3", f"{m('k_2')}", f"{m('m_1')} ↔ {m('m_3')}", "Solo resorte (sin amortiguador)"],
       ["4", f"{m('b_3')}", f"{m('m_2')} ↔ {m('m_3')}", "Solo amortiguador (sin resorte)"],
       ["5", f"{m('k_3')}", f"{m('m_3')} ↔ Piso", "Solo resorte"]],
      [2.0, 2.6, 3.2, 8.2], "Conexiones del sistema.", "conexiones", alinear=[1, 1, 1, 0])
P(f"Una consecuencia de esta topología orienta todo el análisis: **{m('m_2')} se une al resto del sistema "
  f"únicamente por el amortiguador {m('b_3')}**. Como un amortiguador solo transmite fuerza cuando hay "
  f"velocidad relativa entre sus extremos, {m('m_2')} solo puede ser arrastrada por {m('m_3')} mientras esta "
  "se mueve. Esto aparecerá en la función de transferencia de la sección 4 y servirá como prueba física del "
  "simulador en la sección 5.")

H2("1.2 Hipótesis del modelo")
VIÑ("Las masas son cuerpos rígidos con movimiento de traslación vertical (un grado de libertad cada una).",
    f"Los resortes son lineales y sin masa: ejercen una fuerza proporcional a su elongación, {m('F_k=k Δℓ')}.",
    f"Los amortiguadores son viscosos lineales y sin masa: ejercen una fuerza proporcional a la velocidad relativa "
    f"de sus extremos, {m('F_b=b Δℓ' + D1)}.",
    "El techo y el piso son fijos e indeformables.",
    "El sistema parte del reposo en su posición de equilibrio estático (condiciones iniciales nulas).",
    f"La masa asignada al grupo es M1: la fuerza externa {m('F(t)')} actúa únicamente sobre {m('m_1')}, "
    f"de modo que {m('F_2=F_3=0')}.")

H2("1.3 Convención de signos y equilibrio estático")
P(f"Los desplazamientos {m('y_1')}, {m('y_2')} y {m('y_3')} se toman **positivos hacia abajo**, en el mismo "
  "sentido de las flechas del esquema, y se miden **desde la posición de equilibrio estático** de cada masa. "
  "Con esta referencia la gravedad no aparece en las ecuaciones de movimiento. Para justificarlo, sea "
  f"{m('q')} el vector de desplazamientos medidos desde la configuración con los resortes sin deformar. "
  "Las ecuaciones completas, con el peso de cada masa, son")
EQ(f"M q{D2}+C q{D1}+K q=f(t)+g M[■(1@1@1)]#(@)", "grav")
P(f"donde {m('M')}, {m('C')} y {m('K')} son las matrices de masa, amortiguamiento y rigidez que se deducen en "
  f"la sección 3. En el equilibrio estático ({m('f=0')}, sin movimiento) los resortes quedan precargados con una "
  f"deformación {m('δ')} que cumple")
EQ("K δ=g M[■(1@1@1)]#(@)", "estatico")
P(f"Al escribir {m('q=δ+y')}, como {m('δ')} es constante ({m(f'q{D1}=y{D1}')}, {m(f'q{D2}=y{D2}')}), el término "
  f"{m('K δ')} cancela exactamente al peso y queda")
EQ(f"M y{D2}+C y{D1}+K y=f(t)#(@)", "sinpeso")
P("Es decir: **el peso se equilibra con la precarga estática de los resortes**, y medir desde el equilibrio "
  "permite trabajar solo con las fuerzas dinámicas. Esto es válido porque el modelo es lineal.")

H2("1.4 Excitación")
P(f"La fuerza externa es un pulso rectangular de amplitud {m('A')} y duración {m('t_F')}, aplicado sobre {m('m_1')}:")
EQ('F(t)={■(A,&0≤t<t_F@0,&t≥t_F )┤=A[u(t)-u(t-t_F )]#(@)', "fuerza")
P(f"donde {m('u(t)')} es el escalón unitario. Su transformada de Laplace es "
  f"{m('F(s)=A(1-e^(-t_F s))∕s')}. Si {m('t_F')} es igual al tiempo total de simulación, la fuerza se "
  "comporta como un escalón sostenido, caso que se usa para verificar el estado estacionario.")

# -----------------------------------------------------------------------------
H1("2. Diagramas de cuerpo libre")
P("Para dibujar los diagramas se supone una configuración con todos los desplazamientos y velocidades "
  f"positivos, con {m('y_1>y_3')} y {m(f'y{D1}_2>y{D1}_3')}. Cada elemento elástico o viscoso actúa en el "
  "sentido que se opone a su deformación. El razonamiento clave es que **la fuerza de un elemento que une "
  "dos masas depende de la deformación relativa**, no de la posición absoluta de cada una:")
VIÑ(f"El resorte {m('k_2')} une {m('m_1')} (arriba) con {m('m_3')} (abajo). Su elongación es "
    f"{m('y_3-y_1')}. Si {m('m_1')} baja más que {m('m_3')} ({m('y_1>y_3')}), el resorte se comprime una "
    f"cantidad {m('y_1-y_3')}: empuja a {m('m_1')} hacia arriba con {m('k_2 (y_1-y_3)')} y a {m('m_3')} hacia "
    "abajo con la misma magnitud (acción y reacción).",
    f"El amortiguador {m('b_3')} une {m('m_2')} con {m('m_3')}. Con {m(f'y{D1}_2>y{D1}_3')} se acorta y frena a "
    f"{m('m_2')} con {m(f'b_3 (y{D1}_2-y{D1}_3)')} hacia arriba, mientras arrastra a {m('m_3')} hacia abajo "
    "con la misma fuerza.",
    f"Los elementos que van a tierra ({m('k_1')}, {m('b_1')}, {m('k_4')}, {m('b_2')}, {m('k_3')}) se deforman "
    "con el desplazamiento o la velocidad absolutos de la masa a la que se unen.")
FIGURA("fig_dcl.png", 6.3, "Diagramas de cuerpo libre de las tres masas (fuerzas dinámicas medidas desde el "
       f"equilibrio estático; el peso y la precarga se cancelan según la ecuación ([[eq:sinpeso]])). "
       "Las flechas grises indican el sentido positivo.", "dcl")
P("Equivocar el signo del acoplamiento es el error más común en este tipo de modelos y produce un sistema "
  "inestable, cuyas respuestas crecen sin límite. La simetría de las matrices de la sección 3 sirve para "
  "detectarlo.")

# -----------------------------------------------------------------------------
H1("3. Ecuaciones de movimiento")
H2("3.1 Segunda ley de Newton para cada masa")
P(f"Sumando las fuerzas de cada diagrama (positivas hacia abajo) e igualando a {m(f'm_i y{D2}_i')}:")
EQ(f"m_1 {ydd(1)}=F(t)-k_1 y_1-b_1 {yd(1)}-k_2 (y_1-y_3 )#(@)", "m1")
EQ(f"m_2 {ydd(2)}=-k_4 y_2-b_2 {yd(2)}-b_3 ({yd(2)}-{yd(3)})#(@)", "m2")
EQ(f"m_3 {ydd(3)}=-k_3 y_3+k_2 (y_1-y_3 )+b_3 ({yd(2)}-{yd(3)})#(@)", "m3")
P(f"Nótese que los términos de acoplamiento aparecen con signos opuestos en las dos masas que unen: "
  f"{m('-k_2 (y_1-y_3 )')} en {m('m_1')} y {m('+k_2 (y_1-y_3 )')} en {m('m_3')}; "
  f"{m(f'-b_3 ({yd(2)}-{yd(3)})')} en {m('m_2')} y {m(f'+b_3 ({yd(2)}-{yd(3)})')} en {m('m_3')}. "
  "Pasando todos los términos al lado izquierdo:")
EQ(f"█(m_1 {ydd(1)}+b_1 {yd(1)}+(k_1+k_2 ) y_1-k_2 y_3&=F(t)@"
   f"m_2 {ydd(2)}+(b_2+b_3 ) {yd(2)}-b_3 {yd(3)}+k_4 y_2&=0@"
   f"m_3 {ydd(3)}-b_3 {yd(2)}+b_3 {yd(3)}-k_2 y_1+(k_2+k_3 ) y_3&=0)#(@)", "canonicas")

H2("3.2 Forma matricial")
P(f"El sistema ([[eq:canonicas]]) tiene la forma canónica {m(f'M y{D2}+C y{D1}+K y=f(t)')} con")
EQ("M=[■(m_1&0&0@0&m_2&0@0&0&m_3 )],  C=[■(b_1&0&0@0&b_2+b_3&-b_3@0&-b_3&b_3 )]#(@)", "MC")
EQ("K=[■(k_1+k_2&0&-k_2@0&k_4&0@-k_2&0&k_2+k_3 )],  f(t)=[■(F(t)@0@0)],  y=[■(y_1@y_2@y_3 )]#(@)", "Kf")
P("Estas matrices permiten verificar el modelo antes de resolverlo:")
VIÑ(f"**{m('C')} y {m('K')} son simétricas** ({m('C_12=C_21')}, {m('K_13=K_31=-k_2')}, {m('C_23=C_32=-b_3')}). "
    "Es una propiedad garantizada en sistemas mecánicos pasivos, porque cada elemento que une dos masas "
    "aparece con el mismo signo en las dos ecuaciones. Una matriz asimétrica delataría un error de signo.",
    f"**Los ceros en las posiciones (1,2) y (2,1)** de ambas matrices reflejan que {m('m_1')} y {m('m_2')} "
    "no están conectadas directamente.",
    f"**{m('K_23=K_32=0')} pero {m('C_23=C_32=-b_3')}**: entre {m('m_2')} y {m('m_3')} hay un amortiguador "
    "y ningún resorte, así que el acoplamiento aparece en C y no en K.",
    f"**{m('M')} es diagonal**: no hay acoplamiento inercial, lo que simplifica la integración numérica (sección 6).")
P(f"Además, {m('K')} y {m('C')} son definidas positivas, porque todos sus menores principales son positivos "
  "para parámetros físicos positivos:")
EQ(f"k_1+k_2>0,  (k_1+k_2 ) k_4>0,  det{FA}K=k_4 (k_1 k_2+k_1 k_3+k_2 k_3 )>0#(@)", "Kpd")
EQ(f"b_1>0,  b_1 (b_2+b_3 )>0,  det{FA}C=b_1 b_2 b_3>0#(@)", "Cpd")
P(f"Con la energía mecánica {m(f'E=1/2 y{D1}^T M y{D1}+1/2 y^T K y')}, que es positiva, la ecuación de movimiento da")
EQ(f"dE/dt=F(t) {yd(1)}-y{D1}^T C y{D1}#(@)", "energia")
P(f"Cuando la fuerza se retira, {m(f'dE∕dt=-y{D1}^T C y{D1}<0')}: la energía solo puede disminuir y la respuesta "
  "debe decaer. El sistema es estable, y una simulación que diverja indica un error de implementación, no "
  "una propiedad del sistema.")

# -----------------------------------------------------------------------------
H1("4. Funciones de transferencia")
H2("4.1 Transformada de Laplace")
P(f"Con condiciones iniciales nulas, la transformada de Laplace de {m(f'M y{D2}+C y{D1}+K y=f(t)')} es")
EQ("(M s^2+C s+K) Y(s)=Z(s) Y(s)=[■(F(s)@0@0)]#(@)", "laplace")
P("La matriz de impedancia mecánica queda")
EQ("Z(s)=[■(A(s)&0&-k_2@0&B(s)&-b_3 s@-k_2&-b_3 s&D(s) )]#(@)", "Z")
P("donde se definieron los tres polinomios de segundo grado")
EQ("█(A(s)&=m_1 s^2+b_1 s+(k_1+k_2 )@B(s)&=m_2 s^2+(b_2+b_3 ) s+k_4@D(s)&=m_3 s^2+b_3 s+(k_2+k_3 ))#(@)", "ABD")

H2("4.2 Polinomio característico")
P(f"El denominador común de las tres funciones de transferencia es {m(f'Δ(s)=det{FA}Z(s)')}. "
  "Desarrollando por cofactores a lo largo de la primera fila:")
EQ(f"Δ(s)=A(s)|■(B(s)&-b_3 s@-b_3 s&D(s))|-0⋅|■(0&-b_3 s@-k_2&D(s))|+(-k_2 )|■(0&B(s)@-k_2&-b_3 s)|#(@)", "cof")
P(f"El primer menor vale {m('B(s)D(s)-b_3^2 s^2')} y el tercero vale {m('0⋅(-b_3 s)-B(s)(-k_2 )=k_2 B(s)')}. Por tanto")
EQ("▭(Δ(s)=A(s)[B(s)D(s)-b_3^2 s^2 ]-k_2^2 B(s))#(@)", "Delta")

H2("4.3 Regla de Cramer")
P(f"Para cada desplazamiento {m('Y_j (s)')} se reemplaza la columna {m('j')} de {m('Z(s)')} por el vector de "
  f"fuerzas {m('[F(s), 0, 0]^T')}, y {m(f'Y_j (s)=det{FA}Z_j (s)∕Δ(s)')}:")
EQ(f"det{FA}Z_1=|■(F(s)&0&-k_2@0&B(s)&-b_3 s@0&-b_3 s&D(s))|=F(s)[B(s)D(s)-b_3^2 s^2 ]#(@)", "Z1")
EQ(f"det{FA}Z_2=|■(A(s)&F(s)&-k_2@0&0&-b_3 s@-k_2&0&D(s))|=-F(s)|■(0&-b_3 s@-k_2&D(s))|=k_2 b_3 s F(s)#(@)", "Z2")
EQ(f"det{FA}Z_3=|■(A(s)&0&F(s)@0&B(s)&0@-k_2&-b_3 s&0)|=F(s)|■(0&B(s)@-k_2&-b_3 s)|=k_2 B(s) F(s)#(@)", "Z3")
P(f"En {m('Z_2')} se desarrolló por la segunda columna, cuyo único término no nulo es {m('F(s)')} en la "
  f"posición (1,2) con signo {m('(-1)^(1+2)=-1')}; en {m('Z_3')}, por la tercera columna. Dividiendo entre "
  f"{m('Δ(s)')} se obtienen las tres funciones de transferencia:")
EQ("▭((Y_1 (s))/(F(s))=(B(s)D(s)-b_3^2 s^2)/(Δ(s)))#(@)", "FT1")
EQ("▭((Y_2 (s))/(F(s))=(k_2 b_3 s)/(Δ(s)))#(@)", "FT2")
EQ("▭((Y_3 (s))/(F(s))=(k_2 B(s))/(Δ(s)))#(@)", "FT3")
P(f"El numerador de {m('Y_1∕F')} se deja factorizado en términos de {m('B(s)')} y {m('D(s)')} porque así se "
  "lee su estructura; su forma expandida, junto con los coeficientes de Δ(s), está en el Anexo A. Las tres "
  "expresiones se verificaron además de forma simbólica (SymPy), invirtiendo Z(s) directamente.")

# -----------------------------------------------------------------------------
H1("5. Análisis de los resultados")
H2("5.1 Orden del sistema")
P(f"{m('Δ(s)')} es un polinomio de **grado 6**, con coeficiente principal {m('m_1 m_2 m_3')} y término "
  "independiente")
EQ("Δ(0)=k_4 (k_1 k_2+k_1 k_3+k_2 k_3 )#(@)", "Delta0")
P("El grado coincide con lo esperado: tres grados de libertad, cada uno descrito por una ecuación de segundo "
  "orden, dan seis estados y por tanto seis polos. Un grado distinto delataría un error algebraico.")

H2(f"5.2 El cero en el origen de Y₂/F")
P(f"La función {m('Y_2 (s)∕F(s)')} tiene un **cero en s = 0**. No es una casualidad ni un error: significa que, "
  f"ante una fuerza constante, el desplazamiento permanente de {m('m_2')} es nulo. Con el teorema del valor "
  f"final y una fuerza escalón {m('F(s)=A∕s')}:")
EQ("y_2 (∞)=lim┬(s→0) s Y_2 (s)=lim┬(s→0) s⋅(k_2 b_3 s)/(Δ(s))⋅A/s=(k_2 b_3⋅0⋅A)/(Δ(0))=0#(@)", "y2inf")
P(f"Físicamente la explicación es directa: {m('m_2')} se une al resto del sistema solo por el amortiguador "
  f"{m('b_3')}, y un amortiguador **no transmite fuerza en estado estacionario**, porque sin velocidad relativa no "
  f"hay fuerza viscosa. Por eso {m('m_2')} solo se mueve mientras {m('m_3')} se está moviendo, y cuando todo "
  f"se detiene vuelve a su equilibrio, sostenida únicamente por {m('k_4')}. Para las otras dos masas la "
  "fuerza sí se transmite por los resortes:")
EQ("y_1 (∞)=((k_2+k_3 ) A)/(k_1 k_2+k_1 k_3+k_2 k_3 ),    y_3 (∞)=(k_2 A)/(k_1 k_2+k_1 k_3+k_2 k_3 )#(@)", "y13inf")
P(f"Son exactamente las soluciones de {m('K y=f')}. En ellas no aparecen {m('k_4')} ni {m('m_2')}, otra "
  f"confirmación de que la rama de {m('m_2')} no soporta carga estática. Con el pulso de duración finita, "
  f"{m('s F(s)→0')} cuando {m('s→0')} y todas las masas regresan a cero.")

H2("5.3 Caso de prueba")
P("Para verificar el modelo y el programa se usa el siguiente conjunto de parámetros, que también son los "
  "valores por defecto de la aplicación:")
TABLA(["Parámetro", "Valor", "Parámetro", "Valor"],
      [[m("m_1"), "1.0 kg", m("b_1"), "2.0 N·s/m"],
       [m("m_2"), "1.5 kg", m("b_2"), "3.0 N·s/m"],
       [m("m_3"), "2.0 kg", m("b_3"), "4.0 N·s/m"],
       [m("k_1"), "100 N/m", f"Amplitud {m('A')}", "10 N"],
       [m("k_2"), "150 N/m", f"Duración {m('t_F')}", "0.5 s"],
       [m("k_3"), "200 N/m", f"Tiempo total {m('T')}", "5.0 s"],
       [m("k_4"), "120 N/m", f"Muestras {m('N')}", "2001"]],
      [3.4, 3.4, 4.2, 3.4], "Parámetros del caso de prueba.", "parametros", alinear=[1, 1, 1, 1])
P("Al sustituir estos valores en las expresiones generales:")
EQ("Δ(s)=3s^6+26s^5+1567s^4+9484s^3+208360s^2+659000s+7800000#(@)", "Delta_num")
EQ("█((Y_1 (s))/(F(s))&=(3s^4+20s^3+777s^2+2930s+42000)/(Δ(s))@(Y_2 (s))/(F(s))&=(600s)/(Δ(s))@"
   "(Y_3 (s))/(F(s))&=(225s^2+1050s+18000)/(Δ(s)))#(@)", "FT_num")
P(f"Las frecuencias naturales no amortiguadas son las raíces de los valores propios de {m('M^(-1) K')}. Como "
  f"{m('m_2')} no tiene resortes hacia otras masas, una de ellas es exactamente la de {m('m_2')} sola, "
  f"{m('√(k_4∕m_2 )')}; las otras dos salen del bloque {m('m_1')}–{m('m_3')}:")
EQ('ω_1=√80=8.944" rad/s",  ω_2=10.000" rad/s",  ω_3=√325=18.028" rad/s"#(@)', "omegas")
P("es decir, f = 1.42, 1.59 y 2.87 Hz. Los seis polos, raíces de Δ(s), forman tres pares complejos conjugados, "
  "todos en el semiplano izquierdo, lo que confirma la estabilidad:")
filas_polos = []
for z in POLOS:
    wn = abs(z); zeta = -z.real / wn
    filas_polos.append([f"−{-z.real:.4f} ± j{z.imag:.4f}", f"{wn:.3f}", f"{zeta:.4f}", f"{z.imag / (2 * np.pi):.3f}"])
TABLA(["Par de polos (1/s)", "|λ| (rad/s)", "Amortiguamiento ζ", "Frec. amortiguada (Hz)"],
      filas_polos, [5.4, 3.0, 3.6, 4.0], "Polos del sistema para el caso de prueba.", "polos", alinear=[1, 1, 1, 1])
P(f"Los módulos de los polos (9.14, 9.82 y 17.97 rad/s) son cercanos, pero no iguales, a las frecuencias "
  f"naturales: el amortiguamiento no es proporcional ({m('C')} no es combinación de {m('M')} y {m('K')}), así "
  f"que acopla los modos. Dos modos están poco amortiguados (ζ ≈ 0.055–0.06) y dominan la oscilación libre; "
  f"el tercero (ζ ≈ 0.30) se extingue rápido.")

H2("5.4 Respuesta simulada y desplazamientos máximos")
P("La Figura [[fig:respuesta]] muestra la respuesta del caso de prueba calculada por el motor del programa "
  "(método descrito en la sección 6). La Tabla [[tab:maximos]] resume los desplazamientos característicos "
  "que pide la Actividad 6.")
FIGURA("fig_respuesta.png", 6.1, "Fuerza aplicada y desplazamientos del caso de prueba (motor C#, "
       f"{m('Δt=0.0025')} s). Se marca el máximo absoluto de cada masa.", "respuesta")
filas_max = []
for k, nombre in (("y1", "y_1"), ("y2", "y_2"), ("y3", "y_3")):
    mx, mn, ab, tt = EST[k]
    filas_max.append([m(nombre), "+" + cien(mx), "−" + cien(-mn), cien(ab), f"{tt:.4f}"])
TABLA(["Masa", "Máx. positivo (m)", "Mín. negativo (m)", "Máx. absoluto (m)", "t del máx. abs. (s)"],
      filas_max, [1.8, 3.4, 3.4, 3.4, 3.4], "Desplazamientos característicos del caso de prueba.", "maximos",
      alinear=[1, 1, 1, 1, 1])
P(f"La secuencia es la que anticipa la topología. {m('m_1')}, que recibe la fuerza, alcanza su máximo "
  f"({cien(EST['y1'][2])} m) a los {EST['y1'][3]:.2f} s, mientras el pulso todavía actúa. {m('m_3')} responde a "
  f"través de {m('k_2')} con un retardo pequeño (máximo de {cien(EST['y3'][2])} m a los {EST['y3'][3]:.4f} s). "
  f"{m('m_2')}, que solo recibe energía por el amortiguador {m('b_3')}, se mueve mucho menos "
  f"({cien(EST['y2'][2])} m) y llega a su máximo hasta los {EST['y2'][3]:.3f} s, cuando ya terminó el pulso. "
  "Después de 0.5 s el sistema oscila libremente y la amplitud decae, como exige el análisis de energía.")

H2("5.5 Prueba de estado estacionario")
P("Si la fuerza se mantiene durante toda la simulación, la respuesta debe tender a los valores estáticos de "
  f"la ecuación ([[eq:y13inf]]): {m('y_1→0.05385')} m, {m('y_2→0')} y {m('y_3→0.02308')} m. La Figura "
  "[[fig:estacionario]] muestra que el simulador reproduce los tres valores. En particular, que "
  f"{m('y_2')} vuelva exactamente a cero es la mejor evidencia de que el modelo está bien construido: si "
  f"hubiera, por error, un resorte entre {m('m_2')} y {m('m_3')}, {m('y_2')} quedaría desplazada.")
FIGURA("fig_estacionario.png", 6.1, f"Respuesta a una fuerza sostenida de 10 N ({m('t_F=T=10')} s). "
       "Las líneas punteadas son los valores estáticos calculados analíticamente.", "estacionario")

# -----------------------------------------------------------------------------
H1("6. Método numérico")
H2("6.1 Representación en espacio de estados")
P(f"Los métodos de Runge-Kutta integran sistemas de **primer orden**. Se define el vector de estado de seis "
  f"componentes con los desplazamientos y las velocidades {m(f'v_i={yd("i")}')}:")
EQ("x=[■(y_1&y_2&y_3&v_1&v_2&v_3 )]^T#(@)", "estado")
EQ(f"x{D1}=[■(v@M^(-1) (f(t)-C v-K y))]=[■(0&I@-M^(-1) K&-M^(-1) C)] x+[■(0@M^(-1) e_1 )] F(t)#(@)", "ee")
P(f"Como {m('M')} es diagonal, **no hay que invertir ninguna matriz**: basta dividir cada ecuación entre su "
  "masa. Las tres aceleraciones quedan")
EQ(f"█({vd(1)}&=(F(t)-b_1 v_1-(k_1+k_2 ) y_1+k_2 y_3)/m_1 @"
   f"{vd(2)}&=(-(b_2+b_3 ) v_2+b_3 v_3-k_4 y_2)/m_2 @"
   f"{vd(3)}&=(b_3 v_2-b_3 v_3+k_2 y_1-(k_2+k_3 ) y_3)/m_3 )#(@)", "aceleraciones")
P("Estas tres líneas son literalmente las que implementa la función Derivada del programa (Anexo B).")

H2("6.2 Método de Runge-Kutta de cuarto orden")
P(f"Con paso {m('h=T∕(N-1)')}, el método clásico de cuarto orden (RK4) avanza el estado de {m('t_n')} a "
  f"{m('t_(n+1)=t_n+h')} así (se usa {m('κ')} para las pendientes, para no confundirlas con las rigideces):")
EQ("█(κ_1&=f(x_n )@κ_2&=f(x_n+h/2 κ_1 )@κ_3&=f(x_n+h/2 κ_2 )@κ_4&=f(x_n+h κ_3 )@"
   "x_(n+1)&=x_n+h/6 (κ_1+2κ_2+2κ_3+κ_4 ))#(@)", "rk4")
P("Se eligió RK4 por las siguientes razones:")
VIÑ(f"**Precisión.** Su error local es {m('O(h^5)')} y el global {m('O(h^4)')}: al reducir el paso a la mitad el "
    "error se divide entre 16. Con pasos razonables da una precisión muy superior a la de Euler sin un costo "
    "prohibitivo (cuatro evaluaciones de la derivada por paso).",
    "**Es autoarrancable.** No necesita valores de pasos anteriores, a diferencia de los métodos multipaso. "
    "Esto importa porque el usuario puede cambiar el número de muestras entre corridas.",
    "**No inyecta energía artificial.** En sistemas oscilatorios poco amortiguados, como este, Euler explícito "
    "hace crecer la amplitud de forma espuria. RK4, con pasos adecuados, conserva la energía con gran exactitud: "
    "con b = 0 la energía simulada varía menos de 6×10⁻⁷ (relativo) en 20 s.",
    "**Limitación reconocida.** RK4 es explícito; con amortiguamientos muy altos o masas muy pequeñas el sistema se "
    "vuelve rígido (stiff) y exige pasos muy pequeños. El programa detecta esta situación y la reporta (6.4).")

H2("6.3 Tratamiento de la discontinuidad de la fuerza")
P(f"El pulso rectangular es **discontinuo** en {m('t=t_F')}. RK4 supone que la derivada es suave dentro de cada "
  "paso; si se evalúa F(t) en los instantes intermedios de un paso que cruza el salto, el método pierde su "
  "orden y se comporta como uno de primer orden. Por eso el motor aplica dos reglas:")
NUM(f"Si {m('t_F')} cae dentro de un paso {m('(t_n, t_(n+1))')}, ese paso se **parte en dos subpasos** que "
    f"terminan y empiezan exactamente en {m('t_F')}. Así RK4 nunca integra a través del salto.",
    "Dentro de cada (sub)paso la fuerza es constante y se evalúa en su punto medio. De este modo el resultado no "
    f"depende del valor que se le asigne a F justo en el instante {m('t_F')}.")
P("La Figura [[fig:convergencia]] y la Tabla [[tab:convergencia]] comparan el error frente a la solución "
  "analítica exacta (calculada con la exponencial de la matriz de estado) con este tratamiento y sin él.")
FIGURA("fig_convergencia.png", 5.9, "Error máximo de RK4 frente a la solución exacta, en función del paso.", "convergencia")
filas_conv = []
for i, r in enumerate(conv):
    orden = "—" if i == 0 else f"{np.log2(conv[i - 1]['error_paso_partido'] / r['error_paso_partido']):.2f}"
    filas_conv.append([f"{r['dt']:.5f}", cien(r["error_paso_partido"], 2), orden, cien(r["error_ingenuo"], 2)])
TABLA(["Paso Δt (s)", "Error con paso partido (m)", "Orden observado", "Error sin tratar el salto (m)"],
      filas_conv, [3.0, 4.6, 3.4, 4.6], "Convergencia del método en el caso de prueba.", "convergencia",
      alinear=[1, 1, 1, 1])
P("Con el paso del caso de prueba (Δt = 0.0025 s) el tratamiento de la discontinuidad reduce el error de "
  "2.4×10⁻⁴ m a 9.7×10⁻⁹ m, es decir, más de cuatro órdenes de magnitud, y conserva el orden 4 teórico "
  "(pendiente 4 en la figura). Sin él, la pendiente es 1: el error solo se reduce a la mitad al reducir el paso "
  "a la mitad, sin importar que el método sea de cuarto orden.")

H2("6.4 Criterio para el paso de integración")
P(f"El paso debe resolver la oscilación más rápida del sistema. Con {m('ω_\"max\"')} la mayor frecuencia natural, "
  f"el periodo mínimo es {m('T_\"min\"=2π∕ω_\"max\"')}, y se exigen al menos 20 pasos por periodo:")
EQ('h≤T_"min"/20=(2π)/(20 ω_"max")#(@)', "criterio")
P(f"En el caso de prueba {m('ω_\"max\"=18.03')} rad/s, {m('T_\"min\"=0.349')} s y el paso recomendado es "
  f"{m('h≤0.0174')} s, que equivale a 288 muestras en 5 s. Con 2001 muestras ({m('h=0.0025')} s) hay unos 140 "
  "pasos por periodo, con amplio margen. Si el usuario pide menos muestras de las recomendadas, el programa lo "
  "advierte e indica cuántas usar.")
P(f"Cuando domina el amortiguamiento, la escala más rápida ya no es una oscilación. Para cubrir ese caso el "
  f"programa acota el módulo de los valores propios del sistema. Si {m('(λ^2 M+λ C+K)φ=0')}, al multiplicar "
  f"por {m('φ^H')} se obtiene una ecuación escalar {m('λ^2+c λ+k=0')}, con {m('c')} entre 0 y el mayor valor "
  f"propio {m(f'c{TIL}_\"max\"')} de {m('M^(-1∕2) C M^(-1∕2)')}, y {m('k')} entre 0 y {m('ω_\"max\"^2')}. "
  "Sus raíces cumplen")
EQ(f'|λ|≤ρ=max{FA}(ω_"max",c{TIL}_"max")#(@)', "rho")
P("La región de estabilidad de RK4 contiene el semicírculo izquierdo de radio ≈ 2.61, así que se exige "
  f"{m('ρ h≤2.5')}. Si no se cumple, la solución numérica divergiría, y el programa **rechaza** la "
  "configuración indicando el número mínimo de muestras. El criterio de precisión ([[eq:criterio]]) "
  f"también se aplica con ρ en lugar de {m('ω_\"max\"')}; en sistemas poco amortiguados, como el caso de "
  f"prueba, ambos coinciden ({m('ρ=ω_\"max\"=18.03')} rad/s).")

H2("6.5 Validación de las entradas")
P("Antes de simular, el programa valida los parámetros. Se distinguen los **errores**, que impiden simular, de "
  "las **advertencias**, que señalan configuraciones físicamente válidas pero inusuales:")
TABLA(["Regla", "Condición", "Tipo", "Razón"],
      [["Masas", m("m_i≤0"), "Error", "División por cero en la aceleración; una masa no positiva no es física."],
       ["Rigideces", m("k_i<0"), "Error", "Un resorte con k < 0 aporta energía y desestabiliza el sistema."],
       ["Amortiguamientos", m("b_i<0"), "Error", "Un amortiguamiento negativo produce una respuesta divergente."],
       ["Sin resortes", m("k_1=k_2=k_3=k_4=0"), "Error", "No hay restitución; el sistema deriva sin retornar."],
       ["Tiempo total", m("T≤0"), "Error", "No hay intervalo que integrar."],
       ["Muestras", m("N<2"), "Error", "El paso h = T/(N−1) no está definido."],
       ["Duración de F", m("t_F<0") + " o " + m("t_F>T"), "Error", "Fuera del intervalo simulado."],
       ["Factor de escala", "≤ 0", "Error", "Colapsa o invierte la animación (no entra al cálculo)."],
       ["Valores no finitos", "NaN, ±∞", "Error", "No representan una magnitud física."],
       ["Estabilidad", m("ρ h>2.5"), "Error", "RK4 divergiría; se indica el N mínimo."],
       ["Precisión", m('h>T_"min"∕20'), "Advertencia", "Resultados poco confiables; se indica el N recomendado."],
       ["Resorte ausente", m("k_i=0"), "Advertencia", "Válido (elemento ausente), pero cambia el comportamiento."],
       ["Sin amortiguamiento", m("b_1=b_2=b_3=0"), "Advertencia", "La oscilación no decae; es lo esperado."],
       ["Fuerza nula", m("A=0") + " o " + m("t_F=0"), "Advertencia", "La respuesta es idénticamente cero."]],
      [3.0, 4.6, 2.3, 6.6], "Reglas de validación.", "validacion", alinear=[0, 1, 1, 0])
P("La decisión de diseño es deliberada: **k = 0 se permite pero se advierte**, porque es físicamente válido "
  "(un elemento que no está), mientras que **m = 0 se rechaza**, porque rompe la matemática del modelo. "
  "Distinguir lo inválido de lo inusual evita bloquear configuraciones legítimas.")

H2("6.6 Implementación y verificación del motor")
P("El motor está escrito en C# (.NET Framework 4.8), en la carpeta Modelo del proyecto, separado de la "
  "interfaz. La clase Simulador **no guarda estado**: no tiene campos estáticos mutables y cada llamada crea "
  "sus propios arreglos. Por eso la aplicación puede simular una y otra vez, con parámetros distintos, sin "
  "reiniciarse. Las estadísticas de la Actividad 6 se calculan en un solo recorrido de cada arreglo. El máximo "
  "positivo y el mínimo negativo se inicializan con el primer valor y no con cero, para no reportar un "
  "extremo que nunca ocurrió. El factor de escala solo se usa en la animación y nunca entra al cálculo.")
P("Un proyecto de pruebas automáticas (SimuladorTresMasas.Pruebas) verifica el motor; sus 56 comprobaciones "
  "pasan. Las principales son:")
TABLA(["Prueba", "Criterio", "Resultado"],
      [["Frecuencias naturales", "Iguales a √80, 10 y √325 rad/s", "Error < 10⁻¹⁰"],
       ["Solución exacta", "Error máximo en el caso de prueba", "5.4×10⁻⁹ m"],
       ["Orden de convergencia", "Pendiente entre 3.7 y 4.3", "3.99"],
       ["Salto entre muestras", f"{m('t_F=0.5013')} s: cociente de diferencias ≈ 16", "15.5"],
       ["Estado estacionario", f"{m('y_1')}, {m('y_2')}, {m('y_3')} a los 40 s", "0.0538462, 1×10⁻¹², 0.0230769 m"],
       ["Sin estado", "Dos corridas iguales → arreglos idénticos", "Idénticos"],
       ["Factor de escala", "1 y 500 dan los mismos números", "Idénticos"],
       ["Linealidad", "Duplicar A duplica la respuesta", "Diferencia < 10⁻¹⁴"],
       ["Energía (b = 0)", "Deriva relativa en 20 s", "5.8×10⁻⁷"],
       ["Disipación (b > 0)", f"{m('E(t)')} no crece después de {m('t_F')}", "Cumple"],
       ["Validación", "15 configuraciones inválidas rechazadas, 4 advertencias", "Cumple"]],
      [4.0, 7.4, 4.8], "Pruebas automáticas del motor.", "pruebas", alinear=[0, 0, 1])

# -----------------------------------------------------------------------------
H1("7. Conclusiones")
P(f"El sistema no es una cadena en serie sino una estructura en Y invertida, y esa topología determina su "
  f"comportamiento. Las ecuaciones de movimiento conducen a matrices de amortiguamiento y rigidez simétricas y "
  f"definidas positivas, lo que valida los signos del modelo y garantiza su estabilidad. El polinomio "
  f"característico es de grado 6, como corresponde a tres grados de libertad, y las tres funciones de "
  f"transferencia se obtuvieron por la regla de Cramer y se confirmaron simbólicamente.")
P(f"El resultado más revelador es el cero en el origen de {m('Y_2∕F')}: como {m('m_2')} solo se une al sistema "
  f"por el amortiguador {m('b_3')}, no puede recibir carga estática y su desplazamiento permanente ante una "
  f"fuerza sostenida es nulo. La simulación lo confirma ({m('y_2')} termina en 10⁻¹² m), igual que los "
  f"valores estáticos de {m('m_1')} y {m('m_3')}, que coinciden con la solución analítica.")
P(f"En el caso de prueba, {m('m_1')} alcanza el mayor desplazamiento (7.91 cm a los 0.22 s), {m('m_3')} la "
  f"sigue a través de {m('k_2')} (5.49 cm) y {m('m_2')} responde tarde y con poca amplitud (1.65 cm a los "
  f"1.085 s). Una vez retirada la fuerza, la oscilación libre está dominada por dos modos poco amortiguados "
  f"(ζ ≈ 0.055–0.06) de 1.4 a 2.9 Hz y decae de forma sostenida, como exige el balance de energía.")
P("En lo numérico, RK4 resultó adecuado para este sistema. Su orden 4, sin embargo, solo se conserva si "
  "se trata la discontinuidad de la fuerza: partir el paso en el instante en que se apaga el pulso redujo el "
  "error en más de cuatro órdenes de magnitud. Los criterios de paso (20 pasos por periodo mínimo y el límite "
  "de estabilidad ρh ≤ 2.5), la validación de entradas y un motor sin estado completan una implementación que "
  "el usuario puede reconfigurar y volver a ejecutar sin reiniciar la aplicación.")

# -----------------------------------------------------------------------------
SALTO()
H1("Anexo A. Coeficientes del polinomio característico")
P(f"Expandiendo la ecuación ([[eq:Delta]]) se obtiene {m('Δ(s)=∑_(i=0)^6 a_i s^i')}, con los coeficientes:")
EQ("█(a_6&=m_1 m_2 m_3@a_5&=b_1 m_2 m_3+b_2 m_1 m_3+b_3 m_1 m_2+b_3 m_1 m_3@"
   "a_4&=b_1 b_2 m_3+b_1 b_3 m_2+b_1 b_3 m_3+b_2 b_3 m_1+k_1 m_2 m_3@&  +k_2 m_1 m_2+k_2 m_2 m_3+k_3 m_1 m_2+k_4 m_1 m_3@"
   "a_3&=b_1 b_2 b_3+b_1 k_2 m_2+b_1 k_3 m_2+b_1 k_4 m_3+b_2 k_1 m_3+b_2 k_2 m_1+b_2 k_2 m_3@"
   "&  +b_2 k_3 m_1+b_3 k_1 m_2+b_3 k_1 m_3+b_3 k_2 m_1+b_3 k_2 m_2+b_3 k_2 m_3+b_3 k_3 m_1+b_3 k_4 m_1@"
   "a_2&=b_1 b_2 k_2+b_1 b_2 k_3+b_1 b_3 k_2+b_1 b_3 k_3+b_1 b_3 k_4+b_2 b_3 k_1+b_2 b_3 k_2@"
   "&  +k_1 k_2 m_2+k_1 k_3 m_2+k_1 k_4 m_3+k_2 k_3 m_2+k_2 k_4 m_1+k_2 k_4 m_3+k_3 k_4 m_1@"
   "a_1&=b_1 k_2 k_4+b_1 k_3 k_4+b_2 k_1 k_2+b_2 k_1 k_3+b_2 k_2 k_3@"
   "&  +b_3 k_1 k_2+b_3 k_1 k_3+b_3 k_1 k_4+b_3 k_2 k_3+b_3 k_2 k_4@a_0&=k_4 (k_1 k_2+k_1 k_3+k_2 k_3 ))")
P(f"Numeradores expandidos de {m('Y_1∕F')} y {m('Y_3∕F')}:")
EQ("█(B(s)D(s)-b_3^2 s^2&=m_2 m_3 s^4+(b_2 m_3+b_3 m_2+b_3 m_3 ) s^3+(b_2 b_3+k_2 m_2+k_3 m_2+k_4 m_3 ) s^2@"
   "&  +(b_2 k_2+b_2 k_3+b_3 k_2+b_3 k_3+b_3 k_4 ) s+k_4 (k_2+k_3 ))#(@)", "N1exp")
EQ("k_2 B(s)=k_2 m_2 s^2+k_2 (b_2+b_3 ) s+k_2 k_4#(@)", "N3exp")

H1("Anexo B. Correspondencia entre el modelo y el código")
P(f"Lado derecho del sistema de primer orden (ecuación [[eq:aceleraciones]]), tal como aparece en "
  "Modelo/Simulador.cs:")
CODIGO("""private static double[] Derivada(double[] x, double F, ParametrosSimulacion p)
{
    double y1 = x[0], y2 = x[1], y3 = x[2], v1 = x[3], v2 = x[4], v3 = x[5];

    double a1 = (F - p.B1 * v1 - (p.K1 + p.K2) * y1 + p.K2 * y3) / p.M1;
    double a2 = (  - (p.B2 + p.B3) * v2 + p.B3 * v3 - p.K4 * y2) / p.M2;
    double a3 = (    p.B3 * v2 - p.B3 * v3 + p.K2 * y1 - (p.K2 + p.K3) * y3) / p.M3;

    return new double[] { v1, v2, v3, a1, a2, a3 };
}""")
P("Paso de integración con el tratamiento de la discontinuidad (sección 6.3):")
CODIGO("""double tc = p.DuracionFuerza;
if (t0 < tc && tc < t1)
{
    x = PasoRK4(x, t0, tc - t0, p);     // hasta el instante en que se apaga F
    x = PasoRK4(x, tc, t1 - tc, p);     // desde ese instante hasta t1
}
else
{
    x = PasoRK4(x, t0, t1 - t0, p);
}""")


# =============================================================================
#                                 RENDER
# =============================================================================
def resolver_numeros():
    eq_n, fig_n, tab_n = {}, {}, {}
    for b in BLOQUES:
        if b[0] == "eq" and b[2]:
            eq_n[b[2]] = len(eq_n) + 1
        elif b[0] == "fig":
            fig_n[b[4]] = len(fig_n) + 1
        elif b[0] == "tab":
            tab_n[b[5]] = len(tab_n) + 1
    return eq_n, fig_n, tab_n

EQN, FIGN, TABN = resolver_numeros()

def refs(t):
    def r(mo):
        tipo, nom = mo.group(1), mo.group(2)
        return str({"eq": EQN, "fig": FIGN, "tab": TABN}[tipo][nom])
    return re.sub(r"\[\[(eq|fig|tab):([^\]]+)\]\]", r, t)

def runs(par, texto, tam=None, color=None, cursiva=False):
    """Añade texto con **negrita** a un párrafo."""
    partes = re.split(r"(\*\*.+?\*\*)", refs(texto))
    for parte in partes:
        if not parte:
            continue
        negrita = parte.startswith("**") and parte.endswith("**")
        run = par.add_run(parte[2:-2] if negrita else parte)
        run.bold = negrita or None
        run.italic = cursiva or None
        if tam: run.font.size = Pt(tam)
        if color: run.font.color.rgb = color

def sombrear(celda, color):
    tcPr = celda._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:val"), "clear"); shd.set(qn("w:color"), "auto"); shd.set(qn("w:fill"), color)
    tcPr.append(shd)

def campo(par, instr, texto=""):
    def fc(tipo):
        e = OxmlElement("w:fldChar"); e.set(qn("w:fldCharType"), tipo); return e
    r1 = par.add_run(); r1._r.append(fc("begin"))
    r2 = par.add_run(); it = OxmlElement("w:instrText"); it.set(qn("xml:space"), "preserve"); it.text = instr; r2._r.append(it)
    r3 = par.add_run(); r3._r.append(fc("separate"))
    par.add_run(texto)
    r5 = par.add_run(); r5._r.append(fc("end"))

def pie(doc, texto):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_before = Pt(3)
    p.paragraph_format.space_after = Pt(10)
    runs(p, texto, tam=9.5, color=GRIS)
    return p

def construir():
    doc = Document()
    sec = doc.sections[0]
    sec.page_width, sec.page_height = Inches(8.5), Inches(11)
    for lado in ("left_margin", "right_margin", "top_margin", "bottom_margin"):
        setattr(sec, lado, Cm(2.5))
    sec.different_first_page_header_footer = True

    st = doc.styles
    normal = st["Normal"]
    normal.font.name = "Cambria"; normal.font.size = Pt(11)
    normal.element.rPr.rFonts.set(qn("w:eastAsia"), "Cambria")
    normal.paragraph_format.space_after = Pt(6)
    normal.paragraph_format.line_spacing = 1.15
    for nombre, tam, antes, despues in (("Heading 1", 14, 18, 8), ("Heading 2", 12, 12, 4)):
        h = st[nombre]
        h.font.name = "Cambria"; h.font.size = Pt(tam); h.font.bold = True; h.font.italic = False
        h.font.color.rgb = AZUL
        rf = h.element.rPr.rFonts
        for a in ("w:asciiTheme", "w:hAnsiTheme", "w:eastAsiaTheme", "w:cstheme"):
            if rf.get(qn(a)) is not None:
                del rf.attrib[qn(a)]
        rf.set(qn("w:ascii"), "Cambria"); rf.set(qn("w:hAnsi"), "Cambria")
        h.paragraph_format.space_before = Pt(antes); h.paragraph_format.space_after = Pt(despues)
        h.paragraph_format.keep_with_next = True
    for nombre in ("List Bullet", "List Number"):
        st[nombre].paragraph_format.space_after = Pt(3)

    # ------------------------------------------------------------- portada
    def centrado(texto, tam, negrita=False, antes=0, despues=4, color=None):
        p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.space_before = Pt(antes); p.paragraph_format.space_after = Pt(despues)
        r = p.add_run(texto); r.font.size = Pt(tam); r.bold = negrita or None
        if color: r.font.color.rgb = color
        return p
    centrado("UNIVERSIDAD PEDAGÓGICA Y TECNOLÓGICA DE COLOMBIA", 14, True, antes=24)
    centrado("Facultad de Ingeniería", 12)
    centrado("Escuela de Ingeniería de Sistemas y Computación", 12)
    centrado("Simulación de Computadores", 12, despues=90)
    centrado("TALLER FINAL", 16, True, color=AZUL)
    centrado("Modelamiento y simulación de un sistema mecánico de tres masas, "
             "cuatro resortes y tres amortiguadores", 15, True, despues=10, color=AZUL)
    p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    runs(p, "Parte 1: modelo matemático, funciones de transferencia y motor de simulación", tam=12, cursiva=True)
    p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.space_after = Pt(80)
    runs(p, "Masa asignada: **M1** (la fuerza externa actúa sobre " + m("m_1") + ")", tam=12)
    centrado("Integrantes", 12, True)
    centrado("Edwar Esteban Fonseca Jiménez", 12, despues=2)
    centrado("David Sebastián Quijano Obando", 12, despues=2)
    centrado("Marlon Andrés Delgado López", 12, despues=90)
    centrado("Tunja, 30 de noviembre de 2026", 12)
    doc.add_paragraph().add_run().add_break(WD_BREAK.PAGE)

    # --------------------------------------------------------- contenido
    p = doc.add_paragraph(); r = p.add_run("Contenido"); r.bold = True; r.font.size = Pt(14); r.font.color.rgb = AZUL
    campo(doc.add_paragraph(), 'TOC \\o "1-2" \\h \\z \\u', "Actualice el índice.")
    doc.add_paragraph().add_run().add_break(WD_BREAK.PAGE)

    # pie de página con número
    fp = sec.footer.paragraphs[0]; fp.alignment = WD_ALIGN_PARAGRAPH.CENTER
    campo(fp, "PAGE", "1")

    # ------------------------------------------------------------- bloques
    for b in BLOQUES:
        tipo = b[0]
        if tipo == "h1":
            doc.add_heading(b[1], level=1)
        elif tipo == "h2":
            doc.add_heading(b[1], level=2)
        elif tipo == "p":
            p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
            runs(p, b[1])
        elif tipo in ("bul", "num"):
            for item in b[1]:
                p = doc.add_paragraph(style="List Bullet" if tipo == "bul" else "List Number")
                p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
                runs(p, item)
        elif tipo == "eq":
            texto = b[1]
            if b[2]:
                texto = texto.replace("#(@)", f"#({EQN[b[2]]})")
            else:
                texto = texto.replace("#(@)", "")
            texto = re.sub(r",\s{2,}", ",  ", texto)
            p = doc.add_paragraph("⟦eq⟧" + texto)
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            p.paragraph_format.space_before = Pt(4); p.paragraph_format.space_after = Pt(6)
        elif tipo == "fig":
            _, archivo, ancho, texto, et = b
            p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            p.paragraph_format.keep_with_next = True; p.paragraph_format.space_after = Pt(0)
            p.add_run().add_picture(os.path.join(FIG, archivo), width=Inches(ancho))
            pie(doc, f"**Figura {FIGN[et]}.** " + texto)
        elif tipo == "tab":
            _, cab, filas, anchos, texto, et, alinear = b
            pt = pie(doc, f"**Tabla {TABN[et]}.** " + texto)
            pt.paragraph_format.keep_with_next = True; pt.paragraph_format.space_after = Pt(3)
            t = doc.add_table(rows=1 + len(filas), cols=len(cab))
            t.style = "Table Grid"; t.alignment = WD_TABLE_ALIGNMENT.CENTER
            for j, c in enumerate(cab):
                celda = t.rows[0].cells[j]; celda.text = ""
                pc = celda.paragraphs[0]; pc.alignment = WD_ALIGN_PARAGRAPH.CENTER
                runs(pc, "**" + c + "**", tam=10); sombrear(celda, "DCE6F2")
            for i, fila in enumerate(filas, start=1):
                for j, valor in enumerate(fila):
                    celda = t.rows[i].cells[j]; celda.text = ""
                    pc = celda.paragraphs[0]
                    pc.alignment = WD_ALIGN_PARAGRAPH.CENTER if (alinear and alinear[j]) else WD_ALIGN_PARAGRAPH.LEFT
                    runs(pc, valor, tam=10)
            for fila in t.rows:
                for j, celda in enumerate(fila.cells):
                    celda.width = Cm(anchos[j])
                    for pc in celda.paragraphs:
                        pc.paragraph_format.space_after = Pt(1); pc.paragraph_format.space_before = Pt(1)
                        pc.paragraph_format.line_spacing = 1.0
            doc.add_paragraph().paragraph_format.space_after = Pt(2)
        elif tipo == "code":
            for linea in b[1].split("\n"):
                p = doc.add_paragraph(); p.paragraph_format.space_after = Pt(0); p.paragraph_format.line_spacing = 1.0
                p.paragraph_format.left_indent = Cm(0.5)
                r = p.add_run(linea if linea else " "); r.font.name = "Consolas"; r.font.size = Pt(8.5)
                r._element.rPr.rFonts.set(qn("w:hAnsi"), "Consolas")
                pPr = p._p.get_or_add_pPr(); shd = OxmlElement("w:shd")
                shd.set(qn("w:val"), "clear"); shd.set(qn("w:color"), "auto"); shd.set(qn("w:fill"), "F3F3F3")
                pPr.append(shd)
            doc.add_paragraph().paragraph_format.space_after = Pt(2)
        elif tipo == "brk":
            doc.add_paragraph().add_run().add_break(WD_BREAK.PAGE)

    cp = doc.core_properties
    cp.author = "Edwar Esteban Fonseca Jiménez"
    cp.last_modified_by = "Edwar Esteban Fonseca Jiménez"
    cp.title = "Taller final — Sistema mecánico de tres masas (Parte 1)"
    cp.subject = "Simulación de Computadores — UPTC"
    cp.comments = ""
    cp.keywords = ""

    salida = os.path.join(RAIZ, "borrador.docx")
    doc.save(salida)
    print("Borrador:", salida)
    print(f"Ecuaciones numeradas: {len(EQN)}, figuras: {len(FIGN)}, tablas: {len(TABN)}")


if __name__ == "__main__":
    construir()
