# Roadmap — Taller Final de Simulación de Computadores
### Sistema mecánico de 3 masas, 4 resortes y 3 amortiguadores

**Asignatura:** Simulación de Computadores — UPTC, Ingeniería de Sistemas y Computación
**Entrega:** lunes 30 de noviembre, 8:00 a.m. — carpeta comprimida al aula virtual (PDF del análisis + proyecto de Visual Studio)
**Integrantes que ejecutan:** Edwar Esteban Fonseca Jiménez (Parte 1) · David Sebastián Quijano Obando (Parte 2)
**También listado en el grupo:** Marlon Andrés Delgado López

> **Nota administrativa:** el taller dice *"Entrega en equipos iguales a los de la evaluación"*. Los tres aparecen asignados a **M1** en la lista del docente. Decidan antes del domingo si el nombre de Marlon va o no en la portada del PDF, y si no va, tengan lista una frase corta para el docente. Es mejor resolverlo antes de subir que después.

---

## 0. Hallazgos críticos antes de empezar (léanlo los dos)

Esto sale de leer el PDF y el esquema con lupa. No lo salten: tres de estos puntos pueden costarles nota.

### 0.1 La fuerza va sobre **m₁**
En la lista final del taller, los tres integrantes del grupo tienen asignado **M1**. Entonces:

$$F(t) \text{ actúa únicamente sobre } m_1, \quad \text{y } F_2 = F_3 = 0$$

**Confírmenlo con el docente igual.** El enunciado dice que la masa "será asignada por el docente durante la clase". Si en clase les dijeron otra cosa, toda la Actividad 1 cambia de numeradores. Es un mensaje de WhatsApp; no arranquen sin esa confirmación.

### 0.2 Topología real del esquema (no es una cadena en serie)
Este es el error más probable del taller. El esquema **no** es `techo–m₁–m₂–m₃–piso`. Es una estructura en **Y invertida**:

| Conexión | Elementos | Entre |
|---|---|---|
| 1 | k₁ ∥ b₁ | Techo ↔ m₁ |
| 2 | k₄ ∥ b₂ | Techo ↔ m₂ |
| 3 | **k₂ solo** (sin amortiguador) | m₁ ↔ m₃ |
| 4 | **b₃ solo** (sin resorte) | m₂ ↔ m₃ |
| 5 | k₃ | m₃ ↔ Piso |

Las dos ramas superiores (m₁ y m₂) cuelgan independientes del techo y **se unen abajo en m₃**, que además está anclada al piso por k₃. m₁ y m₂ no se tocan entre sí: se comunican solo a través de m₃.

Consecuencia de diseño: **m₂ se conecta al resto del sistema únicamente por un amortiguador.** Eso tiene un efecto físico medible que les sirve de test (ver §5.2).

### 0.3 Restricción dura del docente: *"No se pueden crear controles desde código"*
Todo `TextBox`, `Button`, `Label`, `DataGridView`, `FormsPlot`, `Panel` y `Timer` debe arrastrarse desde el Diseñador y quedar en `Form1.Designer.cs`. Nada de `new Button()` en tiempo de ejecución.

**Matiz importante que no viola la regla:** dibujar con GDI+ (`Graphics`, `Pen`, `DrawLine`) dentro del evento `Paint` de un `Panel` **no es crear controles**, es pintar. La animación se hace así. Lo prohibido sería instanciar un `PictureBox` por cada masa en tiempo de ejecución. Esto define la arquitectura de la Parte 2 — David, léelo dos veces.

### 0.4 Signos y referencia
Las flechas y₁, y₂, y₃ del esquema apuntan **hacia abajo**. Tomamos:
- **y positivo hacia abajo**, medido **desde la posición de equilibrio estático**.
- Al medir desde el equilibrio, **la gravedad se cancela** con la precarga de los resortes y no aparece en las ecuaciones. Justifíquenlo en el documento en dos renglones; es un punto que los docentes suelen preguntar en sustentación.

### 0.5 El reloj
Hoy es viernes 27 por la noche. Quedan **viernes noche + sábado + domingo**, con entrega lunes 8:00 a.m. No hay margen para integrar el domingo a medianoche por primera vez. Por eso el §1 es obligatorio y va primero.

---

## 1. Lo primero, y lo hacen JUNTOS (viernes noche, 45–60 min)

Si se saltan este paso, el domingo tendrán dos mitades que no encajan. Es la tarea de mayor retorno de todo el roadmap.

### 1.1 Crear el repositorio y la solución
1. Repositorio en GitHub (privado), ambos con acceso de escritura.
2. Proyecto: **Windows Forms App (.NET Framework 4.8)** o **.NET 8 Windows Forms**. Decídanlo ya y no lo cambien.
   - *Criterio:* si alguno tiene Visual Studio viejo o el laboratorio de la U corre .NET Framework, vayan a **4.8**. Es la opción conservadora y ScottPlot 4 la soporta sin fricción.
3. `.gitignore` de Visual Studio (`bin/`, `obj/`, `.vs/`).
4. Estructura de carpetas:

```
SimuladorTresMasas/
├── Modelo/          <- Edwar
│   ├── ParametrosSimulacion.cs
│   ├── ResultadoSimulacion.cs
│   ├── EstadisticaMasa.cs
│   ├── Validador.cs
│   └── Simulador.cs
├── Form1.cs         <- David
├── Form1.Designer.cs<- David (SOLO David toca este archivo)
└── Program.cs
```

> **Regla de oro para evitar conflictos de merge:** `Form1.Designer.cs` es un archivo generado, enorme y con formato frágil. Git no lo fusiona bien. **Solo David lo modifica.** Edwar nunca abre el Diseñador. A cambio, Edwar es dueño exclusivo de `Modelo/`.

### 1.2 Congelar el contrato de integración
Peguen estas clases tal cual, hagan commit, y **no cambien ni una firma sin avisarle al otro**. Con esto David programa contra el motor desde el minuto cero aunque el motor todavía no exista.

```csharp
namespace SimuladorTresMasas.Modelo
{
    public class ParametrosSimulacion
    {
        public double M1, M2, M3;            // kg
        public double K1, K2, K3, K4;        // N/m
        public double B1, B2, B3;            // N·s/m
        public double Amplitud;              // N
        public double DuracionFuerza;        // s
        public double TiempoTotal;           // s
        public int    NumeroMuestras;        // adimensional
        public double FactorEscala;          // solo visual, NO entra al cálculo
    }

    public class EstadisticaMasa
    {
        public double MaxPositivo;
        public double MinNegativo;
        public double MaxAbsoluto;
        public double TiempoMaxAbsoluto;
    }

    public class ResultadoSimulacion
    {
        public double[] T;                   // tiempo
        public double[] F;                   // fuerza aplicada
        public double[] Y1, Y2, Y3;          // desplazamientos
        public double[] V1, V2, V3;          // velocidades (útiles para depurar)
        public EstadisticaMasa Est1, Est2, Est3;
    }

    public static class Validador
    {
        // Lista vacía = parámetros válidos.
        public static System.Collections.Generic.List<string> Validar(ParametrosSimulacion p);
    }

    public static class Simulador
    {
        public static ResultadoSimulacion Ejecutar(ParametrosSimulacion p);
    }
}
```

### 1.3 Edwar entrega un *stub* esta misma noche
Antes de dormir, Edwar sube un `Simulador.Ejecutar` **falso** que devuelve tres senos amortiguados con las longitudes correctas y las estadísticas calculadas.

```csharp
// STUB temporal: reemplazar por RK4. Permite que David trabaje desde ya.
public static ResultadoSimulacion Ejecutar(ParametrosSimulacion p)
{
    int n = p.NumeroMuestras;
    double dt = p.TiempoTotal / (n - 1);
    var r = new ResultadoSimulacion {
        T = new double[n], F = new double[n],
        Y1 = new double[n], Y2 = new double[n], Y3 = new double[n],
        V1 = new double[n], V2 = new double[n], V3 = new double[n]
    };
    for (int i = 0; i < n; i++) {
        double t = i * dt;
        r.T[i] = t;
        r.F[i] = (t < p.DuracionFuerza) ? p.Amplitud : 0.0;
        r.Y1[i] = 0.08 * Math.Exp(-0.5 * t) * Math.Sin(2 * Math.PI * 1.4 * t);
        r.Y2[i] = 0.02 * Math.Exp(-0.4 * t) * Math.Sin(2 * Math.PI * 1.6 * t);
        r.Y3[i] = 0.05 * Math.Exp(-0.6 * t) * Math.Sin(2 * Math.PI * 2.9 * t);
    }
    // ... calcular Est1, Est2, Est3
    return r;
}
```

**Por qué esto importa:** David puede construir, graficar y animar el domingo completo sin esperar a nadie. Cuando llegue el motor real, solo se reemplaza el cuerpo del método y todo lo demás sigue funcionando. Es la diferencia entre trabajar en paralelo y trabajar en fila.

---

# PARTE 1 — EDWAR
## Modelo matemático + motor de simulación + capa de datos
### Peso en la rúbrica: 40% (modelo) + la porción de "datos" del 20% de gráficos y datos ≈ **50% del taller**

---

### Paso E1 — Diagramas de cuerpo libre (sábado, 1 h)

Dibuja los tres DCL **con editor de ecuaciones o herramienta de dibujo**, no a mano (el taller lo prohíbe explícitamente). Para cada masa, convención: y hacia abajo positivo, fuerzas elásticas y viscosas se oponen al movimiento relativo.

**Razonamiento clave que debe quedar escrito:** la fuerza de un resorte entre dos masas depende de la **elongación relativa**, no de la posición absoluta. El resorte k₂ une m₁ (arriba) con m₃ (abajo): si m₃ baja más que m₁, k₂ se estira en (y₃ − y₁) y **jala a m₁ hacia abajo** y a m₃ hacia arriba. Equivocar este signo es el error clásico y vuelve el sistema inestable (verás las curvas explotar hacia infinito). Si eso pasa en la simulación, el culpable es casi siempre este signo.

### Paso E2 — Ecuaciones de movimiento (sábado, 1 h)

Aplicando 2ª ley de Newton a cada masa:

$$m_1\ddot{y}_1 = F(t) - k_1 y_1 - b_1\dot{y}_1 - k_2(y_1 - y_3)$$

$$m_2\ddot{y}_2 = -k_4 y_2 - b_2\dot{y}_2 - b_3(\dot{y}_2 - \dot{y}_3)$$

$$m_3\ddot{y}_3 = -k_3 y_3 + k_2(y_1 - y_3) + b_3(\dot{y}_2 - \dot{y}_3)$$

Reordenando a la forma canónica $M\ddot{y} + C\dot{y} + Ky = f$:

$$
M=\begin{bmatrix} m_1&0&0\\ 0&m_2&0\\ 0&0&m_3 \end{bmatrix},\quad
C=\begin{bmatrix} b_1&0&0\\ 0&b_2+b_3&-b_3\\ 0&-b_3&b_3 \end{bmatrix},\quad
K=\begin{bmatrix} k_1+k_2&0&-k_2\\ 0&k_4&0\\ -k_2&0&k_2+k_3 \end{bmatrix}
$$

$$f(t) = \begin{bmatrix} F(t)\\ 0\\ 0 \end{bmatrix}$$

**Autoverificación (hazla, toma 30 segundos y detecta el 90% de los errores):**
- ✅ **C y K deben ser simétricas.** Lo son. Si te quedan asimétricas, tienes un signo mal. Es una propiedad garantizada en sistemas mecánicos pasivos.
- ✅ **Los ceros en posición (1,2) y (2,1)** reflejan que m₁ y m₂ no están conectadas directamente. Coincide con el esquema.
- ✅ **C₁₂ = C₂₁ = 0 y K₂₃ = K₃₂ = 0:** m₂ no tiene resorte hacia m₃, solo amortiguador. Por eso aparece en C pero no en K.
- ✅ Ambas matrices son **definidas positivas** → el sistema es estable y la respuesta debe decaer. Verificado numéricamente.

### Paso E3 — Funciones de transferencia (sábado, 1.5 h) — *esto es lo que pide la Actividad 1*

Transformada de Laplace con condiciones iniciales nulas: $(Ms^2 + Cs + K)\,Y(s) = f(s)$. Define los tres polinomios:

$$A(s) = m_1 s^2 + b_1 s + (k_1+k_2)$$
$$B(s) = m_2 s^2 + (b_2+b_3)s + k_4$$
$$D(s) = m_3 s^2 + b_3 s + (k_2+k_3)$$

La matriz de impedancia queda:

$$
Z(s)=\begin{bmatrix} A(s) & 0 & -k_2 \\ 0 & B(s) & -b_3 s \\ -k_2 & -b_3 s & D(s) \end{bmatrix}
$$

**Denominador común (polinomio característico):**

$$\Delta(s) = \det Z(s) = A(s)\big[B(s)D(s) - b_3^2 s^2\big] - k_2^2\,B(s)$$

Por regla de Cramer, las tres funciones de transferencia son:

$$\boxed{\;\frac{Y_1(s)}{F(s)} = \frac{B(s)D(s) - b_3^2 s^2}{\Delta(s)}\;}$$

$$\boxed{\;\frac{Y_2(s)}{F(s)} = \frac{k_2\,b_3\,s}{\Delta(s)}\;}$$

$$\boxed{\;\frac{Y_3(s)}{F(s)} = \frac{k_2\,B(s)}{\Delta(s)}\;}$$

> **Estos resultados ya están verificados simbólicamente.** Desarróllalos tú paso a paso en el documento (el docente evalúa el procedimiento, no el resultado), pero si tu desarrollo no llega a esto, revisa los signos del paso E2.

**Dos observaciones que debes incluir en el documento — valen puntos de análisis:**

1. **Δ(s) es de grado 6.** Correcto: tres grados de libertad × 2 (segundo orden cada uno). Si te da grado distinto, hay un error algebraico.

2. **Y₂/F tiene un cero en el origen (s = 0).** Esto no es casualidad ni error: significa que ante una **fuerza constante**, el desplazamiento permanente de m₂ es **cero**. Físicamente es obvio una vez lo ves: m₂ se conecta al resto solo por el amortiguador b₃, y un amortiguador **no transmite fuerza en estado estacionario** (si no hay velocidad relativa, no hay fuerza viscosa). m₂ solo se mueve mientras m₃ se esté moviendo. Comentar esto en el documento demuestra que entendiste el sistema y no solo manipulaste álgebra.

### Paso E4 — Representación en espacio de estados (sábado, 30 min)

RK4 necesita un sistema de **primer orden**. Define el vector de estado de 6 componentes:

$$x = \begin{bmatrix} y_1 & y_2 & y_3 & v_1 & v_2 & v_3 \end{bmatrix}^T, \qquad v_i = \dot{y}_i$$

$$\dot{x} = \begin{bmatrix} v \\ M^{-1}\big(f(t) - Cv - Ky\big) \end{bmatrix}$$

Como M es diagonal, **no hay que invertir ninguna matriz**: basta dividir cada ecuación por su masa. Esto simplifica el código y es otro motivo para justificar la elección en el documento.

$$\dot{v}_1 = \frac{1}{m_1}\Big[F(t) - b_1 v_1 - (k_1+k_2)y_1 + k_2 y_3\Big]$$
$$\dot{v}_2 = \frac{1}{m_2}\Big[-(b_2+b_3)v_2 + b_3 v_3 - k_4 y_2\Big]$$
$$\dot{v}_3 = \frac{1}{m_3}\Big[b_3 v_2 - b_3 v_3 + k_2 y_1 - (k_2+k_3)y_3\Big]$$

### Paso E5 — Implementar RK4 en C# (sábado tarde, 2 h)

```csharp
private static double[] Derivada(double t, double[] x, ParametrosSimulacion p)
{
    double y1=x[0], y2=x[1], y3=x[2], v1=x[3], v2=x[4], v3=x[5];
    double F = Fuerza(t, p);

    double a1 = ( F - p.B1*v1 - (p.K1+p.K2)*y1 + p.K2*y3 ) / p.M1;
    double a2 = (   - (p.B2+p.B3)*v2 + p.B3*v3 - p.K4*y2 ) / p.M2;
    double a3 = (   p.B3*v2 - p.B3*v3 + p.K2*y1 - (p.K2+p.K3)*y3 ) / p.M3;

    return new double[] { v1, v2, v3, a1, a2, a3 };
}

private static double Fuerza(double t, ParametrosSimulacion p)
    => (t >= 0 && t < p.DuracionFuerza) ? p.Amplitud : 0.0;
```

Paso de integración RK4 clásico, con `dt = TiempoTotal / (NumeroMuestras - 1)`:

```csharp
k1 = Derivada(t,          x,                p);
k2 = Derivada(t + dt/2,   x + (dt/2)*k1,    p);
k3 = Derivada(t + dt/2,   x + (dt/2)*k2,    p);
k4 = Derivada(t + dt,     x + dt*k3,        p);
x  = x + (dt/6)*(k1 + 2*k2 + 2*k3 + k4);
```

(En C# escribe las sumas vectoriales con un bucle `for` de 6 iteraciones o un helper; C# no sobrecarga `+` para `double[]`.)

**Justificación de RK4 para el documento (la Actividad 2 pide justificar el método):**
- Error local O(h⁵), global O(h⁴): con pasos razonables da precisión muy superior a Euler sin costo prohibitivo.
- Es **autoarrancable** (no necesita pasos previos como los métodos multipaso), lo que importa porque el usuario puede cambiar el número de muestras entre corridas.
- Para sistemas oscilatorios poco amortiguados, Euler explícito **inyecta energía** y la amplitud crece artificialmente. RK4 no tiene ese defecto en pasos adecuados. Menciónalo: muestra criterio y no solo "usé RK4 porque lo vimos en clase".
- **Limitación honesta que conviene reconocer:** RK4 es explícito, así que con amortiguamientos muy altos o masas muy pequeñas el sistema se vuelve *stiff* y requiere pasos muy chicos. Para los rangos de este taller no es problema.

**Criterio de paso temporal — conviértelo en una advertencia al usuario:**
Las frecuencias naturales salen de los valores propios de $M^{-1}K$. Con $\omega_{max}$ la mayor, el periodo mínimo es $T_{min}=2\pi/\omega_{max}$, y conviene

$$dt \le \frac{T_{min}}{20}$$

Para el caso de prueba del §5.1: ω = [8.94, 10.00, 18.03] rad/s → T_min ≈ 0.349 s → dt recomendado ≤ 0.0174 s. Con 2001 muestras en 5 s, dt = 0.0025 s: sobra margen.

> **Punto de calidad que te distingue:** implementa este cálculo y, si el usuario pide pocas muestras, muestra una advertencia tipo *"con N muestras el paso es dt = X s; se recomienda al menos M muestras para resolver la dinámica del sistema"*. Es exactamente el tipo de detalle que separa un 4.0 de un 5.0, y conecta la Actividad 2 con la validación.

### Paso E6 — Validación de entradas (sábado tarde, 45 min)

`Validador.Validar` devuelve una lista de mensajes; vacía significa válido. El taller exige evitar "masas nulas o negativas, valores físicos inválidos y configuraciones que impidan realizar la simulación".

| Regla | Condición de error | Razón |
|---|---|---|
| Masas | `Mi <= 0` | División por cero en la aceleración; masa negativa no es física |
| Rigideces | `Ki < 0` | Un resorte con k<0 aporta energía y desestabiliza |
| Amortiguamientos | `Bi < 0` | b<0 es amortiguamiento negativo: respuesta divergente |
| Tiempo total | `TiempoTotal <= 0` | No hay intervalo que integrar |
| Muestras | `NumeroMuestras < 2` | dt indefinido (división por cero en n−1) |
| Duración fuerza | `< 0` o `> TiempoTotal` | Fuera del intervalo simulado |
| Factor de escala | `<= 0` | Colapsa o invierte la animación |
| Paso temporal | `dt > T_min/20` | **Advertencia**, no error: resultados poco confiables |
| Rigidez total nula | `k1=k2=k3=k4=0` | Sin resortes no hay restitución; el sistema deriva sin retornar |

Decisión de diseño a documentar: **k = 0 se permite pero se advierte** (es físicamente válido: un elemento ausente), mientras que **m = 0 se rechaza** (rompe la matemática). Distinguir "inválido" de "inusual" es criterio ingenieril, no pereza.

### Paso E7 — Estadísticas de desplazamiento (sábado noche, 30 min) — *Actividad 6*

Un solo recorrido por arreglo calcula las cuatro cifras:

```csharp
private static EstadisticaMasa Analizar(double[] y, double[] t)
{
    var e = new EstadisticaMasa {
        MaxPositivo = y[0], MinNegativo = y[0],
        MaxAbsoluto = Math.Abs(y[0]), TiempoMaxAbsoluto = t[0]
    };
    for (int i = 1; i < y.Length; i++) {
        if (y[i] > e.MaxPositivo) e.MaxPositivo = y[i];
        if (y[i] < e.MinNegativo) e.MinNegativo = y[i];
        if (Math.Abs(y[i]) > e.MaxAbsoluto) {
            e.MaxAbsoluto = Math.Abs(y[i]);
            e.TiempoMaxAbsoluto = t[i];
        }
    }
    return e;
}
```

**Cuidado con un detalle sutil:** `MaxPositivo` debe inicializarse en `y[0]`, **no en 0**. Si una masa nunca sube por encima de su equilibrio, inicializar en 0 reportaría un máximo positivo falso de 0 que nunca ocurrió. Mismo razonamiento, invertido, para `MinNegativo`.

### Paso E8 — Re-ejecución sin reiniciar la aplicación (domingo mañana, 30 min)

El taller lo exige explícitamente. Tu parte del contrato: `Simulador.Ejecutar` debe ser **sin estado** — toda variable vive dentro del método, no hay campos `static` mutables, y cada llamada crea arreglos nuevos. Así David solo tiene que volver a llamarlo al presionar "Simular".

Verifícalo: llamar `Ejecutar` dos veces seguidas con los mismos parámetros debe dar arreglos idénticos; con parámetros distintos, resultados distintos y sin residuos de la corrida anterior.

### Paso E9 — Redactar el documento PDF (domingo, 2.5 h) — *40% de la nota*

Es la mitad del valor de tu parte y lo que más se descuida. **Editor de ecuaciones obligatorio** (Word con MathType/editor nativo, o LaTeX). Ni una foto, ni un escaneo.

Estructura sugerida:
1. **Portada** — universidad, asignatura, taller, integrantes, fecha.
2. **Descripción del sistema** — esquema, tabla de elementos, convención de signos y justificación de medir desde el equilibrio estático.
3. **Diagramas de cuerpo libre** — los tres, dibujados digitalmente.
4. **Ecuaciones de movimiento** — desarrollo masa por masa (paso E2).
5. **Forma matricial** — M, C, K, y la verificación de simetría como argumento de validez.
6. **Funciones de transferencia** — desarrollo por Cramer, Δ(s), las tres Yᵢ/F (paso E3).
7. **Análisis de los resultados** — grado 6 del denominador, el cero en el origen de Y₂/F y su interpretación física, frecuencias naturales del caso de prueba.
8. **Método numérico** — espacio de estados, RK4, justificación y criterio de dt (paso E5).
9. **Conclusiones** — 3 o 4 párrafos sobre el comportamiento observado.

> **Consejo de redacción:** el numerador de Y₁/F desarrollado completamente es ilegible. Preséntalo **factorizado en términos de A(s), B(s) y D(s)** como en el paso E3, y deja el desarrollo completo en un anexo si quieres. Un docente que lee claridad premia claridad.

### Paso E10 — Entregarle el motor real a David (domingo 2:00 p.m., **hora límite**)

Reemplaza el stub, haz commit y avísale. **Si a las 2:00 p.m. del domingo el motor no está listo, avísale igual** para que no te espere: él puede seguir con el stub y ustedes integran más tarde. Lo que no puede pasar es silencio.

---

# PARTE 2 — DAVID
## Interfaz gráfica + ScottPlot + animación
### Peso en la rúbrica: 20% animación + 20% interfaz y organización + la porción de "gráficos" ≈ **50% del taller**

---

### Paso D1 — Diseñar el formulario en el Diseñador (sábado, 2 h) — *Actividad 3*

Recuerda la restricción: **todo control se arrastra desde el Cuadro de herramientas.** Nada de `new Control()`.

**Layout recomendado** — tres zonas verticales dentro del formulario (unos 1280×800):

```
┌──────────────────────────────────────────────────────────┐
│  [Panel Configuración]  │   [FormsPlot: y1,y2,y3 vs t]   │
│   m1 m2 m3              │                                │
│   k1 k2 k3 k4           │                                │
│   b1 b2 b3              ├────────────────────────────────┤
│   Amplitud  Duración    │   [Panel Animación - GDI+]     │
│   T simul.  N muestras  │                                │
│   Escala                │                                │
│   [Simular] [Animar]    ├────────────────────────────────┤
│   [Reiniciar]           │   [DataGridView resultados]    │
│  [GroupBox Máximos]     │                                │
└──────────────────────────────────────────────────────────┘
```

Controles mínimos a colocar:
- **GroupBox "Parámetros físicos"**: 10 `TextBox` (m₁,m₂,m₃ / k₁,k₂,k₃,k₄ / b₁,b₂,b₃) con su `Label`.
- **GroupBox "Fuerza y simulación"**: `TextBox` para amplitud, duración de la fuerza, tiempo total, número de muestras, factor de escala.
- **Botones**: `btnSimular`, `btnAnimar`, `btnDetener`, `btnReiniciar`.
- **GroupBox "Desplazamientos máximos"**: 12 `Label` de resultado (4 por masa) o un `DataGridView` pequeño de 3 filas.
- **`FormsPlot`** de ScottPlot (ver D2).
- **`Panel` `pnlAnimacion`** con `BorderStyle` visible — aquí se dibuja el mecanismo.
- **`Timer` `tmrAnimacion`** (va a la bandeja de componentes, no es visual).
- **`TrackBar`** opcional para recorrer manualmente las muestras. Suma puntos de usabilidad y cuesta 10 minutos.

**Decisiones de organización que evalúa la rúbrica** (el 20% de "interfaz y organización" no es solo estética):
- Usa `Anchor`/`Dock` para que el formulario se redimensione sin romperse. Un formulario que se descuadra al maximizar se nota de inmediato.
- Nombra los controles con prefijo consistente: `txtM1`, `txtK4`, `btnSimular`, `lblMaxAbs1`. Nunca dejes `textBox7`.
- Pon **valores por defecto razonables** en el Diseñador (los del §5.1). Que el docente abra la app, presione "Simular" y vea algo funcionando de inmediato causa una excelente primera impresión y evita que una celda vacía arruine la demostración.
- Agrupa por significado con `GroupBox`. Diez `TextBox` sueltos se ven como un borrador.

### Paso D2 — Instalar y configurar ScottPlot (sábado, 45 min) — *Actividad 4*

1. `Herramientas → Administrador de paquetes NuGet → Administrar paquetes de la solución`.
2. Instala **`ScottPlot.WinForms`**.
   - *Criterio:* si usas .NET Framework 4.8, instala **ScottPlot 4.1.x** (API `formsPlot1.Plot.AddScatter(...)`). Con .NET 8 puedes usar ScottPlot 5 (API `formsPlot1.Plot.Add.Scatter(...)`). **Son incompatibles entre sí** — fija la versión el sábado y no la cambies, o perderás una hora reescribiendo llamadas.
3. **Compila la solución una vez.** El control `FormsPlot` solo aparece en el Cuadro de herramientas después de compilar.
4. Arrastra `FormsPlot` al formulario (así queda en el Designer y respetas la restricción).

Al graficar:
```csharp
formsPlot1.Plot.Clear();
var s1 = formsPlot1.Plot.AddScatter(r.T, r.Y1, label: "y₁(t) — m₁");
var s2 = formsPlot1.Plot.AddScatter(r.T, r.Y2, label: "y₂(t) — m₂");
var s3 = formsPlot1.Plot.AddScatter(r.T, r.Y3, label: "y₃(t) — m₃");
s1.MarkerSize = 0; s2.MarkerSize = 0; s3.MarkerSize = 0;   // línea limpia
formsPlot1.Plot.Title("Respuesta temporal del sistema de tres masas");
formsPlot1.Plot.XLabel("Tiempo (s)");
formsPlot1.Plot.YLabel("Desplazamiento (m)");
formsPlot1.Plot.Legend(location: ScottPlot.Alignment.UpperRight);
formsPlot1.Refresh();
```

**Detalle que importa:** con 2000+ muestras, los marcadores de punto saturan la gráfica y la vuelven una mancha. `MarkerSize = 0` deja solo la línea. El taller pide "identificación de cada señal mediante colores y leyenda" — asigna colores explícitos y contrastantes en vez de confiar en el ciclo por defecto, y asegúrate de que se distingan también impresos en blanco y negro (el PDF puede imprimirse).

### Paso D3 — Marcador de posición sincronizado (sábado noche, 45 min)

El taller lo pide explícitamente: *"durante la animación deberá visualizarse el avance de la simulación mediante un marcador"*.

Crea **una vez** (no en cada tick) tres marcadores y una línea vertical, y en cada tick solo actualiza sus coordenadas:

```csharp
// al terminar de graficar:
_vline = formsPlot1.Plot.AddVerticalLine(0, Color.Gray, 1, LineStyle.Dash);
_m1 = formsPlot1.Plot.AddMarker(0, 0, MarkerShape.filledCircle, 10, Color.Red);
// ... _m2, _m3

// en cada tick del Timer:
_vline.X = r.T[i];
_m1.X = r.T[i]; _m1.Y = r.Y1[i];
_m2.X = r.T[i]; _m2.Y = r.Y2[i];
_m3.X = r.T[i]; _m3.Y = r.Y3[i];
formsPlot1.Refresh();
```

**Por qué así:** agregar marcadores nuevos en cada tick hace crecer la lista de *plottables* indefinidamente y la aplicación se congela a los pocos segundos. Es el bug de rendimiento más común con ScottPlot animado. Créalos una vez, muévelos siempre.

### Paso D4 — Dibujar el mecanismo con GDI+ (domingo, 3 h) — *Actividad 5, 20% de la nota*

Esta es la parte de mayor peso visual y la que más impresiona en la sustentación. Toda la geometría se dibuja en el evento `Paint` de `pnlAnimacion`.

**Arquitectura (respeta "no crear controles desde código"):**
```csharp
private int _frameActual = 0;
private ResultadoSimulacion _res = null;

private void pnlAnimacion_Paint(object sender, PaintEventArgs e)
{
    if (_res == null) return;
    var g = e.Graphics;
    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
    // ... dibujar soportes, resortes, amortiguadores, masas
}
```

**Mapeo de coordenadas — decide esto antes de escribir una línea de dibujo.** Las coordenadas de pantalla crecen hacia abajo y y(t) también es positiva hacia abajo, así que no hay inversión de signo (una suerte poco frecuente):

```csharp
int YPantalla(double yFisico, int yReposoPx, double escala)
    => yReposoPx + (int)(yFisico * escala);
```

El `FactorEscala` **solo multiplica aquí**. Nunca entra al cálculo físico — el taller lo subraya y el docente seguramente lo revisará.

**Posiciones de reposo según la topología (§0.2):**

```
y = 40    ━━━━━━━━━━━ SOPORTE SUPERIOR (fijo, hachurado) ━━━━━━━━━━━
            │k₁    ║b₁              │k₄    ║b₂
y = 150   ┌─┴──────╨─┐            ┌─┴──────╨─┐
          │    m₁    │            │    m₂    │      ← se mueven con y₁, y₂
          └─────┬────┘            └─────┬────┘
                │k₂                     ║b₃
y = 270   ┌─────┴───────────────────────┴─────┐
          │               m₃                  │     ← se mueve con y₃
          └────────────────┬──────────────────┘
                           │k₃
y = 380   ━━━━━━━━━━━ SOPORTE INFERIOR (fijo, hachurado) ━━━━━━━━━━━
```

**Cómo dibujar cada elemento:**

- **Soportes**: `FillRectangle` + varias `DrawLine` diagonales para el hachurado. Fijos siempre.
- **Masas**: `FillRectangle` con `LinearGradientBrush` azul (imita el esquema del taller) + `DrawRectangle` de borde + `DrawString` centrado con la etiqueta.
- **Resorte (k)**: función reutilizable que recibe `(x, yInicio, yFin, numEspiras, ancho)` y genera un zigzag con `DrawLines` sobre un arreglo de `PointF`. **Clave:** el número de espiras es constante y lo que cambia es la separación entre ellas — así el resorte se ve estirarse y comprimirse de verdad.
- **Amortiguador (b)**: cilindro (`DrawRectangle`) anclado al extremo superior + vástago (`DrawLine`) que entra o sale según la distancia. Lo que varía es **cuánto penetra el vástago**, no el tamaño del cilindro.

```csharp
private void DibujarResorte(Graphics g, Pen p, float x, float y0, float y1,
                            int espiras = 8, float ancho = 14f)
{
    var pts = new System.Collections.Generic.List<PointF>();
    float largo = y1 - y0, paso = largo / (espiras * 2);
    pts.Add(new PointF(x, y0));
    for (int i = 0; i < espiras * 2; i++)
        pts.Add(new PointF(x + (i % 2 == 0 ? ancho : -ancho), y0 + paso * (i + 0.5f)));
    pts.Add(new PointF(x, y1));
    g.DrawLines(p, pts.ToArray());
}
```

**Obligatorio para que no parpadee:** activa el doble búfer. Sin esto la animación tiembla y se ve amateur. Dos opciones, ambas válidas sin crear controles:
- Propiedad `DoubleBuffered = true` del formulario (está en el Diseñador), **o**
- En el constructor: `typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.Instance|BindingFlags.NonPublic).SetValue(pnlAnimacion, true);`

Y en el tick usa `pnlAnimacion.Invalidate();` — nunca dibujes fuera del evento `Paint`.

### Paso D5 — Timer y sincronización (domingo, 1 h)

```csharp
private void tmrAnimacion_Tick(object sender, EventArgs e)
{
    if (_res == null || _frameActual >= _res.T.Length) { tmrAnimacion.Stop(); return; }
    ActualizarMarcadoresScottPlot(_frameActual);
    pnlAnimacion.Invalidate();
    _frameActual += _salto;
}
```

**Problema real que vas a encontrar, y su solución.** Con 2000 muestras y un `Interval` de 20 ms, la animación duraría 40 segundos reales para simular 5 segundos físicos. Peor: Windows Forms no garantiza intervalos menores a ~15 ms, así que bajar el `Interval` no arregla nada.

La solución correcta es **saltar muestras**, no acelerar el timer. Calcula el salto para que la animación dure aproximadamente el tiempo físico simulado:

```csharp
_salto = Math.Max(1, (int)(_res.T.Length / (p.TiempoTotal * 1000.0 / tmrAnimacion.Interval)));
```

Así la animación corre en tiempo real aproximado, independientemente de cuántas muestras pidió el usuario. Documenta esta decisión: es justamente el tipo de criterio que la rúbrica premia en "animación".

### Paso D6 — DataGridView (domingo, 45 min) — *Actividad 7*

Columnas mínimas exigidas: `i`, `t`, `F(t)`, `y₁`, `y₂`, `y₃`.

**Define las columnas en el Diseñador** (botón "Editar columnas" del `DataGridView`), no por código. Nuevamente la restricción.

```csharp
dgvResultados.Rows.Clear();
dgvResultados.SuspendLayout();          // evita repintar en cada fila
for (int i = 0; i < r.T.Length; i++)
    dgvResultados.Rows.Add(i,
        r.T[i].ToString("F4"),  r.F[i].ToString("F3"),
        r.Y1[i].ToString("E4"), r.Y2[i].ToString("E4"), r.Y3[i].ToString("E4"));
dgvResultados.ResumeLayout();
```

**Advertencia de rendimiento:** llenar 2000 filas una por una congela la interfaz varios segundos. Opciones, de menos a más trabajo:
1. `SuspendLayout()`/`ResumeLayout()` y `dgvResultados.RowHeadersVisible = false` — mejora notable, cinco minutos de trabajo.
2. Mejor aún: usa **`VirtualMode = true`** o enlaza por `DataSource` a una lista. Si el tiempo aprieta, la opción 1 es suficiente para la entrega.

**Formato de números:** usa notación científica (`E4`) para los desplazamientos. Son del orden de 10⁻² m o menores, y con `F2` verías puras filas de `0.00`, lo que parece que la simulación no funciona.

### Paso D7 — Cablear todo (domingo, 1 h)

```csharp
private void btnSimular_Click(object sender, EventArgs e)
{
    var p = LeerParametros();                 // con TryParse, nunca Convert.ToDouble
    var errores = Validador.Validar(p);
    if (errores.Count > 0) {
        MessageBox.Show(string.Join("\n", errores), "Parámetros inválidos",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }
    _res = Simulador.Ejecutar(p);
    _escala = p.FactorEscala;
    GraficarScottPlot(_res);
    LlenarTabla(_res);
    MostrarMaximos(_res);
    _frameActual = 0;
    pnlAnimacion.Invalidate();
}
```

**Usa `double.TryParse`, no `Convert.ToDouble`.** Si el usuario escribe "abc" o deja un campo vacío, `Convert` lanza excepción y la aplicación se cierra — delante del docente. `TryParse` devuelve `false` y te deja mostrar un mensaje decente. Ojo también con el separador decimal: en configuración regional de Colombia la coma es el separador. Lo más seguro es usar `CultureInfo.InvariantCulture` de forma consistente en lectura y escritura, y decirlo en la interfaz ("use punto decimal").

Al presionar "Simular" de nuevo todo se recalcula sin reiniciar la app — eso cumple el requisito de la Actividad 2, pero quien lo hace visible eres tú.

---

## 5. Pruebas de verificación conjunta (domingo tarde — háganlas los dos juntos)

### 5.1 Caso de prueba de referencia
Parámetros (úsenlos como valores por defecto del formulario):

| Parámetro | Valor | | Parámetro | Valor |
|---|---|---|---|---|
| m₁ | 1.0 kg | | b₁ | 2.0 N·s/m |
| m₂ | 1.5 kg | | b₂ | 3.0 N·s/m |
| m₃ | 2.0 kg | | b₃ | 4.0 N·s/m |
| k₁ | 100 N/m | | Amplitud F | 10 N |
| k₂ | 150 N/m | | Duración F | 0.5 s |
| k₃ | 200 N/m | | Tiempo total | 5.0 s |
| k₄ | 120 N/m | | N° muestras | 2001 |

**Resultados esperados** (calculados con RK4, dt = 0.0025 s). Si el C# de Edwar da esto, el motor está correcto:

| Masa | Máx. positivo (m) | Mín. negativo (m) | Máx. absoluto (m) | t del máx. abs. (s) |
|---|---|---|---|---|
| y₁ | +7.911×10⁻² | −5.130×10⁻² | 7.911×10⁻² | 0.2200 |
| y₂ | +1.651×10⁻² | −1.308×10⁻² | 1.651×10⁻² | 1.0850 |
| y₃ | +5.493×10⁻² | −3.024×10⁻² | 5.493×10⁻² | 0.3325 |

Frecuencias naturales del sistema: **ω = [8.944, 10.000, 18.028] rad/s** → **f = [1.42, 1.59, 2.87] Hz**. Si cuentan los picos de las curvas en pantalla deben ver ese orden de magnitud. Es una verificación visual rápida.

### 5.2 Prueba física de estado estacionario (la más valiosa)
Pongan **Duración de la fuerza = Tiempo total** (fuerza constante durante toda la simulación) y dejen correr hasta que se amortigüe. Los valores finales deben tender a:

$$y_1 \to 0.05385 \text{ m}, \qquad y_2 \to \mathbf{0} \text{ m}, \qquad y_3 \to 0.02308 \text{ m}$$

**Que y₂ tienda exactamente a cero es la mejor prueba de que todo el modelo está bien.** Es la consecuencia del cero en el origen de Y₂/F (paso E3): m₂ se conecta solo por un amortiguador, y sin velocidad relativa no hay transmisión de fuerza. Si y₂ se queda en un valor distinto de cero, hay un error en la matriz K — probablemente pusieron un resorte entre m₂ y m₃ que no existe.

### 5.3 Pruebas de robustez (hagan cada una antes de empaquetar)
- [ ] m₁ = 0 → mensaje de validación, la app **no** se cae
- [ ] Campo de texto vacío → mensaje claro, no excepción
- [ ] Texto no numérico ("abc") → mensaje claro
- [ ] N° de muestras = 1 → mensaje de validación
- [ ] Simular → cambiar parámetros → Simular otra vez, sin reiniciar la app
- [ ] Animar → Detener → Animar de nuevo
- [ ] Factor de escala 1 vs 500: los **números de la tabla no cambian**, solo el dibujo
- [ ] Maximizar la ventana sin que se descuadre el layout
- [ ] Todos los b = 0 → oscilación sostenida sin decaer (físicamente correcto)

---

## 6. Cronograma conjunto

| Cuándo | Edwar | David |
|---|---|---|
| **Vie 27, noche** | §1 juntos: repo, solución, contrato, stub subido | §1 juntos + instalar ScottPlot |
| **Sáb 28, mañana** | E1–E3: DCL, ecuaciones, funciones de transferencia | D1: formulario completo en el Diseñador |
| **Sáb 28, tarde** | E4–E6: espacio de estados, RK4, validación | D2: ScottPlot graficando con el stub |
| **Sáb 28, noche** | E7: estadísticas de máximos | D3: marcador sincronizado |
| **🔄 Sáb 28, 10 p.m.** | **Punto de control #1 (15 min):** ambos muestran lo que tienen compilando | |
| **Dom 29, mañana** | E8 + empezar E9 (documento) | D4: animación GDI+ (la parte larga) |
| **🔄 Dom 29, 2:00 p.m.** | **Edwar entrega el motor real.** Hora límite. | David reemplaza el stub |
| **Dom 29, tarde** | E9: terminar el documento | D5–D6: Timer y DataGridView |
| **Dom 29, 6 p.m.** | **Integración y pruebas del §5, juntos** | |
| **Dom 29, noche** | Exportar PDF, revisar ecuaciones | D7: cableado final y pulido visual |
| **Dom 29, 10 p.m.** | **Empaquetar y SUBIR** | |
| **Lun 30, 7 a.m.** | Margen de seguridad. Verificar que el ZIP subió bien. | |

> **Suban el domingo en la noche, no el lunes a las 7:30 a.m.** El aula virtual puede fallar, el archivo puede pesar más de lo permitido, o pueden quedarse sin internet. Si suben el domingo y el lunes mejoran algo, vuelven a subir. Un entregable imperfecto subido a tiempo vale mucho más que uno perfecto a las 8:05.

---

## 7. Checklist final antes de comprimir

**Documento (PDF):**
- [ ] Todas las ecuaciones con editor de ecuaciones — **cero fotos, cero escaneos**
- [ ] Los tres DCL dibujados digitalmente
- [ ] Las tres funciones de transferencia completas
- [ ] Justificación del método numérico
- [ ] Portada con los integrantes y la masa asignada (M1)

**Proyecto de Visual Studio:**
- [ ] **Compila desde cero** — prueben en el otro computador antes de subir
- [ ] Ningún control creado desde código (revisen con `Ctrl+F`: `new Button`, `new TextBox`, `new Label`, `Controls.Add`)
- [ ] La fuerza actúa solo sobre m₁
- [ ] Los 10 parámetros son editables
- [ ] Re-simular sin reiniciar funciona
- [ ] Validación activa en todos los campos
- [ ] ScottPlot con leyenda, títulos y **unidades** en los ejes
- [ ] Marcador sincronizado animación ↔ gráfica
- [ ] Animación con los 4 resortes y 3 amortiguadores correctamente conectados
- [ ] Factor de escala afecta **solo** el dibujo
- [ ] Los 4 valores de máximos por masa se muestran
- [ ] DataGridView con las 6 columnas y todas las muestras

**Empaquetado:**
- [ ] **Borren `bin/`, `obj/` y `.vs/`** antes de comprimir — reducen el ZIP de ~80 MB a ~1 MB y evitan el rechazo por tamaño
- [ ] ZIP con el PDF + la carpeta del proyecto
- [ ] Nombre del archivo claro: `Taller_Simulacion_Grupo_M1_Fonseca_Quijano.zip`
- [ ] **Abrir el ZIP descargado del aula virtual** para confirmar que subió completo

---

## 8. Riesgos y planes de contingencia

| Riesgo | Probabilidad | Mitigación |
|---|---|---|
| La masa asignada no es M1 | Media | **Confirmar con el docente hoy mismo.** Cambia los numeradores de las FT y una línea del código |
| Las curvas divergen al infinito | Alta | Error de signo en K o C. Verifiquen la simetría de ambas matrices (§E2) |
| y₂ no tiende a 0 con fuerza constante | Media | Hay un resorte de más entre m₂ y m₃. Revisar la topología del §0.2 |
| Conflicto de merge en `Form1.Designer.cs` | Alta si se descuidan | Solo David toca ese archivo. Sin excepciones |
| La animación parpadea | Alta | Doble búfer + `Invalidate()`, nunca dibujar fuera de `Paint` (§D4) |
| La app se congela al llenar la tabla | Media | `SuspendLayout`/`ResumeLayout` (§D6) |
| ScottPlot no aparece en el Cuadro de herramientas | Alta | Compilar la solución una vez después de instalar el NuGet |
| Incompatibilidad ScottPlot 4 vs 5 | Media | Fijar la versión el sábado y no cambiarla |
| La animación va lentísima | Alta | Saltar muestras, no acelerar el Timer (§D5) |
| Uno de los dos se atrasa | Media | Puntos de control del §6. El stub permite avanzar en paralelo pase lo que pase |

---

## 9. Si sobra tiempo (mejoras de alto impacto por poco esfuerzo)

En orden de retorno sobre esfuerzo invertido:

1. **Botón "Exportar a CSV"** — 15 minutos, y demuestra manejo de datos más allá del mínimo.
2. **TrackBar para recorrer las muestras manualmente** — 20 minutos, mejora notablemente la sustentación porque permite detenerse en el instante del máximo.
3. **Marcar el instante del máximo absoluto en la gráfica** con una anotación — conecta la Actividad 4 con la 6 de forma visible.
4. **Segunda gráfica con F(t)** en un `FormsPlot` aparte — ayuda a explicar la relación causa/efecto.
5. **Mostrar las frecuencias naturales calculadas** en la interfaz — cierra el círculo entre el documento y el programa, y es el detalle que más suele impresionar en sustentación.

No empiecen ninguna de estas antes de tener el §7 completo.

---

*Documento de planeación — Taller Final, Simulación de Computadores, UPTC.*
