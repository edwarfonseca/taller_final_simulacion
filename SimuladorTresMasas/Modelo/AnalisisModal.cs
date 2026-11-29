using System;

namespace SimuladorTresMasas.Modelo
{
    /// <summary>
    /// Análisis modal del sistema: frecuencias naturales y escalas de tiempo que
    /// determinan el paso de integración adecuado para RK4 (roadmap, paso E5).
    ///
    /// Las frecuencias naturales son las raíces cuadradas de los valores propios
    /// de M⁻¹K. Como M es diagonal y positiva, M⁻¹K tiene los mismos valores
    /// propios que la matriz SIMÉTRICA  K̃ = M^(-1/2) K M^(-1/2), que se diagonaliza
    /// de forma robusta con el método de Jacobi.
    /// </summary>
    public static class AnalisisModal
    {
        /// <summary>Criterio de precisión: dt ≤ T_min / 20.</summary>
        public const double PasosPorPeriodoMinimo = 20.0;

        /// <summary>
        /// Criterio de estabilidad de RK4: |λ|·dt ≤ 2.5. La región de estabilidad
        /// de RK4 contiene el semicírculo izquierdo de radio ≈ 2.61; 2.5 deja margen.
        /// </summary>
        public const double LimiteEstabilidadRK4 = 2.5;

        /// <summary>
        /// Frecuencias naturales no amortiguadas ω (rad/s), en orden ascendente.
        /// Requiere masas positivas.
        /// </summary>
        public static double[] FrecuenciasNaturales(ParametrosSimulacion p)
        {
            double[] lambdas = ValoresPropiosSimetrica(Escalar(MatrizK(p), p));
            var w = new double[3];
            for (int i = 0; i < 3; i++) w[i] = Math.Sqrt(Math.Max(lambdas[i], 0.0));
            return w;
        }

        /// <summary>
        /// Cota superior del módulo de los valores propios del sistema en espacio
        /// de estados: ρ ≤ max(ω_max, c̃_max), con c̃ = valores propios de
        /// M^(-1/2) C M^(-1/2). En sistemas poco amortiguados ρ ≈ ω_max; si domina
        /// el amortiguamiento (sistema "stiff"), la cota la fija c̃_max.
        /// </summary>
        public static double CotaRadioEspectral(ParametrosSimulacion p)
        {
            double[] w = FrecuenciasNaturales(p);
            double[] c = ValoresPropiosSimetrica(Escalar(MatrizC(p), p));
            return Math.Max(w[2], c[2]);
        }

        /// <summary>
        /// Muestras recomendadas para resolver la dinámica con precisión:
        /// dt ≤ 2π / (20 ρ)  (equivale a dt ≤ T_min/20 en sistemas subamortiguados).
        /// </summary>
        public static int MuestrasRecomendadas(ParametrosSimulacion p)
        {
            double rho = CotaRadioEspectral(p);
            if (rho <= 0) return 2;
            double dtRec = 2.0 * Math.PI / (PasosPorPeriodoMinimo * rho);
            return MuestrasParaPaso(p.TiempoTotal, dtRec);
        }

        /// <summary>Muestras mínimas para que RK4 sea estable: dt ≤ 2.5 / ρ.</summary>
        public static int MuestrasMinimasEstabilidad(ParametrosSimulacion p)
        {
            double rho = CotaRadioEspectral(p);
            if (rho <= 0) return 2;
            return MuestrasParaPaso(p.TiempoTotal, LimiteEstabilidadRK4 / rho);
        }

        private static int MuestrasParaPaso(double tiempoTotal, double dtMax)
        {
            double pasos = Math.Ceiling(tiempoTotal / dtMax);
            if (pasos > int.MaxValue - 1) return int.MaxValue;
            return (int)pasos + 1;
        }

        // ---------------------------------------------------------------- matrices

        /// <summary>Matriz de rigidez K (ver paso E2).</summary>
        public static double[,] MatrizK(ParametrosSimulacion p)
        {
            return new double[,]
            {
                { p.K1 + p.K2, 0.0,  -p.K2       },
                { 0.0,         p.K4,  0.0        },
                { -p.K2,       0.0,   p.K2 + p.K3 }
            };
        }

        /// <summary>Matriz de amortiguamiento C (ver paso E2).</summary>
        public static double[,] MatrizC(ParametrosSimulacion p)
        {
            return new double[,]
            {
                { p.B1, 0.0,          0.0   },
                { 0.0,  p.B2 + p.B3, -p.B3  },
                { 0.0, -p.B3,         p.B3  }
            };
        }

        /// <summary>Devuelve M^(-1/2) A M^(-1/2) (sigue siendo simétrica).</summary>
        private static double[,] Escalar(double[,] a, ParametrosSimulacion p)
        {
            double[] m = { p.M1, p.M2, p.M3 };
            var r = new double[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    r[i, j] = a[i, j] / Math.Sqrt(m[i] * m[j]);
            return r;
        }

        /// <summary>
        /// Valores propios de una matriz simétrica 3×3 por el método de Jacobi
        /// cíclico (rotaciones planas A ← JᵀAJ hasta anular los términos fuera de
        /// la diagonal). Devuelve los valores en orden ascendente.
        /// </summary>
        internal static double[] ValoresPropiosSimetrica(double[,] entrada)
        {
            const int n = 3;
            var a = (double[,])entrada.Clone();

            double total = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    total += a[i, j] * a[i, j];

            for (int barrido = 0; barrido < 100; barrido++)
            {
                double fuera = a[0, 1] * a[0, 1] + a[0, 2] * a[0, 2] + a[1, 2] * a[1, 2];
                if (fuera <= 1e-30 * total) break;

                for (int pi = 0; pi < n - 1; pi++)
                {
                    for (int qi = pi + 1; qi < n; qi++)
                    {
                        if (a[pi, qi] == 0.0) continue;

                        // Ángulo que anula a[p,q]:  tan(2φ) = 2 a_pq / (a_qq − a_pp)
                        double theta = (a[qi, qi] - a[pi, pi]) / (2.0 * a[pi, qi]);
                        double t;
                        if (Math.Abs(theta) > 1e150) t = 1.0 / (2.0 * theta);
                        else t = (theta >= 0 ? 1.0 : -1.0) / (Math.Abs(theta) + Math.Sqrt(theta * theta + 1.0));
                        double c = 1.0 / Math.Sqrt(t * t + 1.0);
                        double s = t * c;

                        // J = identidad con el bloque de rotación en (p,q)
                        var J = new double[n, n];
                        for (int i = 0; i < n; i++) J[i, i] = 1.0;
                        J[pi, pi] = c; J[qi, qi] = c;
                        J[pi, qi] = s; J[qi, pi] = -s;

                        a = Multiplicar(Multiplicar(Transponer(J), a), J);
                        a[pi, qi] = 0.0; a[qi, pi] = 0.0;   // anulación exacta
                    }
                }
            }

            var valores = new double[] { a[0, 0], a[1, 1], a[2, 2] };
            Array.Sort(valores);
            return valores;
        }

        private static double[,] Multiplicar(double[,] x, double[,] y)
        {
            var r = new double[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                {
                    double suma = 0;
                    for (int k = 0; k < 3; k++) suma += x[i, k] * y[k, j];
                    r[i, j] = suma;
                }
            return r;
        }

        private static double[,] Transponer(double[,] x)
        {
            var r = new double[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    r[i, j] = x[j, i];
            return r;
        }
    }
}
