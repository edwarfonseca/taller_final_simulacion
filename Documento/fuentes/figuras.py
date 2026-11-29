"""
Genera las figuras del informe (Parte 1 — modelo matemático y motor).

  fig_esquema.png       esquema del sistema (topología en Y invertida)
  fig_dcl.png           diagramas de cuerpo libre de m1, m2 y m3
  fig_respuesta.png     respuesta del caso de referencia (datos del motor C#)
  fig_estacionario.png  prueba de estado estacionario (datos del motor C#)
  fig_convergencia.png  error de RK4 frente a la solución exacta

Los datos de respuesta salen de Documento/datos/*.csv, exportados por
SimuladorTresMasas.Pruebas (el mismo motor que usa la aplicación).
Uso:  python figuras.py
"""
import os
import numpy as np
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import matplotlib.ticker
from matplotlib.patches import Rectangle, FancyArrowPatch

AQUI = os.path.dirname(os.path.abspath(__file__))
DATOS = os.path.join(AQUI, "..", "datos")
SALIDA = os.path.join(AQUI, "..", "figuras")
os.makedirs(SALIDA, exist_ok=True)

plt.rcParams.update({
    "font.family": "serif",
    "font.serif": ["Cambria", "STIXGeneral", "DejaVu Serif"],
    "mathtext.fontset": "stix",
    "font.size": 10,
    "axes.titlesize": 10.5,
    "axes.labelsize": 10,
    "legend.fontsize": 9,
    "axes.edgecolor": "#6b6b6b",
    "axes.linewidth": 0.8,
    "xtick.color": "#444444",
    "ytick.color": "#444444",
    "grid.color": "#e3e3e3",
    "grid.linewidth": 0.6,
    "savefig.dpi": 300,
})

# Paleta categórica validada (orden fijo: azul, naranja, aguamarina) + estilos de
# línea distintos para que las series se distingan también impresas en gris.
SERIE = {"y1": ("#257de0", "-"), "y2": ("#f47230", "--"), "y3": ("#00b894", "-.")}
TINTA = "#222222"
GRIS = "#6b6b6b"
MASA_RELLENO = "#cfe2f7"
MASA_BORDE = "#1b4f8a"


def guardar(fig, nombre):
    ruta = os.path.join(SALIDA, nombre)
    fig.savefig(ruta, bbox_inches="tight", facecolor="white")
    plt.close(fig)
    print("  ", nombre)


# ----------------------------------------------------------------- dibujo
def resorte(ax, x, y_sup, y_inf, espiras=6, ancho=0.22, guia=0.28, etiqueta=None, lado=-1):
    largo = y_sup - y_inf
    a, b = y_sup - guia, y_inf + guia
    n = espiras * 2
    ys = [y_sup, a] + [a - (a - b) * (i + 0.5) / n for i in range(n)] + [b, y_inf]
    xs = [x, x] + [x + (ancho if i % 2 == 0 else -ancho) for i in range(n)] + [x, x]
    ax.plot(xs, ys, color=TINTA, lw=1.3, solid_joinstyle="miter")
    if etiqueta:
        ax.text(x + lado * (ancho + 0.14), y_inf + largo / 2, etiqueta,
                ha="right" if lado < 0 else "left", va="center", fontsize=12)


def amortiguador(ax, x, y_sup, y_inf, ancho=0.24, etiqueta=None, lado=1):
    largo = y_sup - y_inf
    cil_sup = y_inf + largo * 0.62
    cil_inf = y_inf + largo * 0.25
    piston = y_inf + largo * 0.45
    ax.plot([x, x], [y_sup, piston], color=TINTA, lw=1.3)                      # vástago
    ax.plot([x - ancho * 0.75, x + ancho * 0.75], [piston, piston], color=TINTA, lw=2.2)  # pistón
    ax.plot([x - ancho, x - ancho, x + ancho, x + ancho],
            [cil_sup, cil_inf, cil_inf, cil_sup], color=TINTA, lw=1.3)          # cilindro
    ax.plot([x, x], [cil_inf, y_inf], color=TINTA, lw=1.3)
    if etiqueta:
        ax.text(x + lado * (ancho + 0.14), y_inf + largo / 2, etiqueta,
                ha="left" if lado > 0 else "right", va="center", fontsize=12)


def soporte(ax, x0, x1, y, arriba=True):
    ax.plot([x0, x1], [y, y], color=TINTA, lw=2.2)
    paso, h = 0.32, 0.28
    s = 1 if arriba else -1
    for xi in np.arange(x0 + 0.05, x1, paso):
        ax.plot([xi, xi + 0.22], [y, y + s * h], color=GRIS, lw=0.9)


def masa(ax, x0, x1, y0, y1, texto):
    ax.add_patch(Rectangle((x0, y0), x1 - x0, y1 - y0, facecolor=MASA_RELLENO,
                           edgecolor=MASA_BORDE, lw=1.6, zorder=3))
    ax.text((x0 + x1) / 2, (y0 + y1) / 2, texto, ha="center", va="center", fontsize=14, zorder=4)


def flecha(ax, x0, y0, x1, y1, color=TINTA, lw=1.4, escala=12):
    ax.add_patch(FancyArrowPatch((x0, y0), (x1, y1), arrowstyle="-|>", mutation_scale=escala,
                                 color=color, lw=lw, shrinkA=0, shrinkB=0, zorder=5))


def desplazamiento(ax, x, y_ref, texto, largo=0.75):
    ax.plot([x - 0.18, x + 0.18], [y_ref, y_ref], color=GRIS, lw=1.0)
    flecha(ax, x, y_ref, x, y_ref - largo, color=GRIS, lw=1.1, escala=10)
    ax.text(x + 0.12, y_ref - largo / 2, texto, ha="left", va="center", fontsize=12)


# --------------------------------------------------------------- esquema
def figura_esquema():
    fig, ax = plt.subplots(figsize=(5.4, 5.6))
    techo, piso = 10.0, 0.6
    m12_inf, m12_sup = 6.2, 7.4
    m3_inf, m3_sup = 2.4, 3.6

    soporte(ax, 0.3, 9.1, techo, arriba=True)
    soporte(ax, 0.3, 9.1, piso, arriba=False)
    ax.text(9.25, techo, "Techo", va="center", fontsize=10, color=GRIS)
    ax.text(9.25, piso, "Piso", va="center", fontsize=10, color=GRIS)

    masa(ax, 0.8, 3.8, m12_inf, m12_sup, "$m_1$")
    masa(ax, 5.6, 8.6, m12_inf, m12_sup, "$m_2$")
    masa(ax, 0.8, 8.6, m3_inf, m3_sup, "$m_3$")

    resorte(ax, 1.75, techo, m12_sup, etiqueta="$k_1$", lado=1)
    amortiguador(ax, 2.95, techo, m12_sup, etiqueta="$b_1$", lado=1)
    resorte(ax, 6.55, techo, m12_sup, etiqueta="$k_4$", lado=1)
    amortiguador(ax, 7.75, techo, m12_sup, etiqueta="$b_2$", lado=1)
    resorte(ax, 2.3, m12_inf, m3_sup, espiras=5, etiqueta="$k_2$", lado=1)
    amortiguador(ax, 7.1, m12_inf, m3_sup, etiqueta="$b_3$", lado=-1)
    resorte(ax, 4.7, m3_inf, piso, espiras=4, guia=0.2, etiqueta="$k_3$", lado=1)

    # Fuerza externa sobre m1
    flecha(ax, 1.08, 8.75, 1.08, m12_sup, color="#c0392b", lw=1.8, escala=14)
    ax.text(0.95, 8.35, "$F(t)$", ha="right", va="center", fontsize=12, color="#c0392b")

    desplazamiento(ax, 4.15, (m12_inf + m12_sup) / 2, "$y_1$")
    desplazamiento(ax, 8.95, (m12_inf + m12_sup) / 2, "$y_2$")
    desplazamiento(ax, 8.95, (m3_inf + m3_sup) / 2, "$y_3$")

    ax.set_xlim(-0.5, 10.2)
    ax.set_ylim(0.1, 10.5)
    ax.set_aspect("equal")
    ax.axis("off")
    guardar(fig, "fig_esquema.png")


# ------------------------------------------------------------------- DCL
def panel_dcl(ax, titulo, nombre, arriba, abajo, y_lbl):
    """Fuerzas hacia arriba salen del borde superior y hacia abajo del inferior.
    Con 3 flechas, la central se rotula en la punta y las laterales al costado."""
    masa(ax, -1.0, 1.0, -0.5, 0.5, nombre)

    def dibujar(lista, signo):
        n = len(lista)
        xs = [0.0] if n == 1 else ([-0.62, 0.62] if n == 2 else [-0.7, 0.0, 0.7])
        y0 = signo * 0.5
        y1 = signo * 1.6
        for x, (txt, color) in zip(xs, lista):
            flecha(ax, x, y0, x, y1, color=color)
            if n == 1 or (n == 3 and x == 0.0):
                ax.text(x, y1 + signo * 0.12, txt, ha="center", va="bottom" if signo > 0 else "top",
                        fontsize=10.5, color=color)
            else:
                lado = -1 if x < 0 else 1
                ax.text(x + lado * 0.2, (y0 + y1) / 2 + signo * 0.05, txt, ha="right" if lado < 0 else "left",
                        va="center", fontsize=10.5, color=color)

    dibujar([(a, TINTA) for a in arriba], +1)
    dibujar(abajo, -1)
    flecha(ax, 1.3, 0.35, 1.3, -0.35, color=GRIS, lw=1.0, escala=9)
    ax.text(1.4, 0.0, y_lbl, ha="left", va="center", fontsize=10, color=GRIS)
    ax.set_title(titulo, fontsize=11, pad=2)
    ax.set_xlim(-2.95, 2.95)
    ax.set_ylim(-2.25, 2.25)
    ax.set_aspect("equal")
    ax.axis("off")


def figura_dcl():
    fig, axs = plt.subplots(1, 3, figsize=(7.2, 2.9))
    rojo = "#c0392b"
    panel_dcl(axs[0], "Masa $m_1$", "$m_1$",
              ["$k_1 y_1$", r"$b_1\dot{y}_1$", "$k_2(y_1-y_3)$"],
              [("$F(t)$", rojo)], "$+y_1$")
    panel_dcl(axs[1], "Masa $m_2$", "$m_2$",
              ["$k_4 y_2$", r"$b_2\dot{y}_2$", r"$b_3(\dot{y}_2-\dot{y}_3)$"],
              [], "$+y_2$")
    panel_dcl(axs[2], "Masa $m_3$", "$m_3$",
              ["$k_3 y_3$"],
              [("$k_2(y_1-y_3)$", TINTA), (r"$b_3(\dot{y}_2-\dot{y}_3)$", TINTA)], "$+y_3$")
    fig.subplots_adjust(wspace=0.02)
    guardar(fig, "fig_dcl.png")


# --------------------------------------------------------------- gráficas
def leer(nombre):
    return np.genfromtxt(os.path.join(DATOS, nombre), delimiter=",", names=True)


def estilo_ejes(ax):
    ax.grid(True)
    ax.set_axisbelow(True)
    for lado in ("top", "right"):
        ax.spines[lado].set_visible(False)


def figura_respuesta():
    d = leer("caso_referencia.csv")
    t = d["t"]
    fig, (a0, a1) = plt.subplots(2, 1, figsize=(6.3, 4.6), sharex=True,
                                 gridspec_kw={"height_ratios": [1, 3.2], "hspace": 0.12})
    a0.plot(t, d["F"], color=TINTA, lw=1.6)
    a0.set_ylabel("$F(t)$ (N)")
    a0.set_ylim(-1.5, 12.5)
    a0.set_yticks([0, 10])
    estilo_ejes(a0)

    nombres = {"y1": "$y_1(t)$ — $m_1$", "y2": "$y_2(t)$ — $m_2$", "y3": "$y_3(t)$ — $m_3$"}
    # posición (t, y) de cada rótulo del máximo absoluto, en zonas libres de curvas
    rotulos = {"y1": (0.42, 0.080), "y3": (0.80, 0.053), "y2": (1.42, 0.037)}
    for k in ("y1", "y2", "y3"):
        color, ls = SERIE[k]
        a1.plot(t, d[k], color=color, ls=ls, lw=1.8, label=nombres[k])
        i = int(np.argmax(np.abs(d[k])))
        a1.plot(t[i], d[k][i], "o", ms=6.5, color=color, mec="white", mew=1.2, zorder=5)
        a1.annotate(f"máx. |{k[0]}$_{k[1]}$| = {abs(d[k][i]):.4f} m\n$t$ = {t[i]:.4f} s", (t[i], d[k][i]),
                    xytext=rotulos[k], textcoords="data", fontsize=8.5, color=TINTA, va="center",
                    arrowprops=dict(arrowstyle="-", color=GRIS, lw=0.7, shrinkA=2, shrinkB=4))
    a1.axhline(0, color=GRIS, lw=0.8)
    a1.set_xlabel("Tiempo (s)")
    a1.set_ylabel("Desplazamiento (m)")
    a1.set_xlim(0, 5)
    a1.legend(loc="upper right", frameon=False)
    estilo_ejes(a1)
    guardar(fig, "fig_respuesta.png")


def figura_estacionario():
    d = leer("estado_estacionario.csv")
    t = d["t"]
    fig, ax = plt.subplots(figsize=(6.3, 3.3))
    finales = {"y1": 0.053846, "y2": 0.0, "y3": 0.023077}
    nombres = {"y1": "$y_1$", "y2": "$y_2$", "y3": "$y_3$"}
    for k in ("y1", "y2", "y3"):
        color, ls = SERIE[k]
        ax.plot(t, d[k], color=color, ls=ls, lw=1.8, label=nombres[k][:-1] + "(t)$")
        ax.axhline(finales[k], color=GRIS, lw=0.8, ls=":")
        ax.text(10.12, finales[k], f"{nombres[k]}$\\to${finales[k]:.5f} m", va="center", fontsize=9)
    ax.set_xlim(0, 10)
    ax.set_xlabel("Tiempo (s)")
    ax.set_ylabel("Desplazamiento (m)")
    ax.legend(loc="upper right", frameon=False, ncol=3, bbox_to_anchor=(1.0, 1.0))
    estilo_ejes(ax)
    guardar(fig, "fig_estacionario.png")


# ------------------------------------------------------ convergencia (NumPy)
P = dict(M1=1.0, M2=1.5, M3=2.0, K1=100., K2=150., K3=200., K4=120., B1=2., B2=3., B3=4.,
         A=10., Tf=0.5, T=5.0)


def matrices(p):
    M = np.diag([p["M1"], p["M2"], p["M3"]])
    K = np.array([[p["K1"] + p["K2"], 0, -p["K2"]], [0, p["K4"], 0], [-p["K2"], 0, p["K2"] + p["K3"]]])
    C = np.array([[p["B1"], 0, 0], [0, p["B2"] + p["B3"], -p["B3"]], [0, -p["B3"], p["B3"]]])
    Mi = np.linalg.inv(M)
    A = np.block([[np.zeros((3, 3)), np.eye(3)], [-Mi @ K, -Mi @ C]])
    Bv = np.concatenate([np.zeros(3), Mi @ np.array([1.0, 0, 0])])
    return A, Bv


def exacta(p, tiempos):
    """Solución exacta del pulso rectangular: x(t) = x_ss + e^{At}(x0 − x_ss) por tramos."""
    A, Bv = matrices(p)
    lam, V = np.linalg.eig(A)
    Vi = np.linalg.inv(V)
    expA = lambda s: (V @ np.diag(np.exp(lam * s)) @ Vi).real
    xss = -np.linalg.solve(A, Bv * p["A"])
    xTf = xss + expA(p["Tf"]) @ (-xss)
    return np.array([xss + expA(s) @ (-xss) if s < p["Tf"] else expA(s - p["Tf"]) @ xTf for s in tiempos])


def rk4(p, n, partir):
    A, Bv = matrices(p)
    dt = p["T"] / (n - 1)
    F = lambda s: p["A"] if 0 <= s < p["Tf"] else 0.0
    x = np.zeros(6)
    X = [x.copy()]
    for i in range(n - 1):
        t0, t1 = i * dt, (i + 1) * dt
        if partir:
            cortes = [t0] + ([p["Tf"]] if t0 < p["Tf"] < t1 else []) + [t1]
            for a, b in zip(cortes[:-1], cortes[1:]):
                h, u = b - a, F((a + b) / 2)
                f = lambda z: A @ z + Bv * u
                k1 = f(x); k2 = f(x + h / 2 * k1); k3 = f(x + h / 2 * k2); k4 = f(x + h * k3)
                x = x + h / 6 * (k1 + 2 * k2 + 2 * k3 + k4)
        else:
            f = lambda s, z: A @ z + Bv * F(s)
            h = dt
            k1 = f(t0, x); k2 = f(t0 + h / 2, x + h / 2 * k1)
            k3 = f(t0 + h / 2, x + h / 2 * k2); k4 = f(t0 + h, x + h * k3)
            x = x + h / 6 * (k1 + 2 * k2 + 2 * k3 + k4)
        X.append(x.copy())
    return np.arange(n) * dt, np.array(X)


def figura_convergencia():
    ns = [126, 251, 501, 1001, 2001, 4001]
    filas = []
    for n in ns:
        t, Xp = rk4(P, n, True)
        _, Xi = rk4(P, n, False)
        E = exacta(P, t)
        filas.append((P["T"] / (n - 1), np.abs(Xp[:, :3] - E[:, :3]).max(), np.abs(Xi[:, :3] - E[:, :3]).max()))
    filas = np.array(filas)
    np.savetxt(os.path.join(DATOS, "convergencia.csv"), filas, delimiter=",",
               header="dt,error_paso_partido,error_ingenuo", comments="")

    fig, ax = plt.subplots(figsize=(6.3, 3.4))
    c1, c2 = "#257de0", "#f47230"
    ax.loglog(filas[:, 0], filas[:, 1], "o-", color=c1, lw=1.8, ms=6.5, mec="white", mew=1.2,
              label="RK4 con el paso partido en $t_F$ (implementado)")
    ax.loglog(filas[:, 0], filas[:, 2], "s--", color=c2, lw=1.8, ms=6.5, mec="white", mew=1.2,
              label="RK4 evaluando $F(t)$ en las etapas (ingenuo)")
    dt = filas[:, 0]
    ax.loglog(dt, filas[2, 1] * (dt / dt[2]) ** 4, ":", color=GRIS, lw=1.0)
    ax.loglog(dt, filas[2, 2] * (dt / dt[2]) ** 1, ":", color=GRIS, lw=1.0)
    # rótulos de pendiente en la zona izquierda, fuera de las curvas y de la leyenda
    ax.text(0.0013, 4.5e-5, r"pendiente 1: error $\propto \Delta t$", ha="left", va="top", fontsize=9, color=GRIS)
    ax.text(0.0013, 2.0e-7, r"pendiente 4: error $\propto \Delta t^4$", ha="left", va="bottom", fontsize=9, color=GRIS)
    ax.set_xlabel(r"Paso de integración $\Delta t$ (s)")
    ax.set_ylabel("Error máximo (m)")
    ax.legend(loc="lower right", frameon=False)
    estilo_ejes(ax)
    ax.grid(True, which="minor", color="#f0f0f0", lw=0.4)
    ax.set_xticks([0.00125, 0.0025, 0.005, 0.01, 0.02, 0.04])
    ax.set_xticklabels(["0.00125", "0.0025", "0.005", "0.01", "0.02", "0.04"])
    ax.xaxis.set_minor_formatter(matplotlib.ticker.NullFormatter())
    guardar(fig, "fig_convergencia.png")
    return filas


if __name__ == "__main__":
    print("Generando figuras en", os.path.normpath(SALIDA))
    figura_esquema()
    figura_dcl()
    figura_respuesta()
    figura_estacionario()
    filas = figura_convergencia()
    print("\n dt (s)      error partido   error ingenuo")
    for f in filas:
        print(f" {f[0]:.5f}    {f[1]:.3e}       {f[2]:.3e}")
