using System;

namespace SimuladorTresMasas.Modelo
{
    /// <summary>
    /// Motor de simulación del sistema de 3 masas, 4 resortes y 3 amortiguadores.
    ///
    /// Modelo (y positivo hacia abajo, medido desde el equilibrio estático):
    ///   m1·y1'' = F(t) − k1·y1 − b1·y1' − k2·(y1 − y3)
    ///   m2·y2'' =      − k4·y2 − b2·y2' − b3·(y2' − y3')
    ///   m3·y3'' =      − k3·y3 + k2·(y1 − y3) + b3·(y2' − y3')
    ///
    /// Espacio de estados (paso E4): x = [y1, y2, y3, v1, v2, v3]ᵀ, x' = f(x, F).
    /// Integración: Runge-Kutta clásico de 4.º orden (paso E5).
    ///
    /// La clase NO tiene estado (paso E8): no hay campos estáticos mutables y cada
    /// llamada a Ejecutar crea sus propios arreglos. Se puede llamar cuantas veces
    /// se quiera sin reiniciar la aplicación.
    /// </summary>
    public static class Simulador
    {
        private const int N_ESTADOS = 6;

        /// <summary>
        /// Simula el sistema con condiciones iniciales nulas (reposo en el equilibrio).
        /// Lanza ArgumentException si los parámetros no pasan Validador.Validar.
        /// </summary>
        public static ResultadoSimulacion Ejecutar(ParametrosSimulacion p)
        {
            if (p == null) throw new ArgumentNullException("p");
            var errores = Validador.Validar(p);
            if (errores.Count > 0)
                throw new ArgumentException("Parámetros inválidos:\n" + string.Join("\n", errores), "p");

            int n = p.NumeroMuestras;
            double dt = p.TiempoTotal / (n - 1);

            var r = new ResultadoSimulacion
            {
                T = new double[n], F = new double[n],
                Y1 = new double[n], Y2 = new double[n], Y3 = new double[n],
                V1 = new double[n], V2 = new double[n], V3 = new double[n]
            };

            // Condiciones iniciales: el sistema parte del reposo en su equilibrio estático.
            double[] x = new double[N_ESTADOS];
            Guardar(r, 0, 0.0, x, p);

            for (int i = 0; i < n - 1; i++)
            {
                // El tiempo se calcula desde el índice (no se acumula) para no arrastrar
                // error de redondeo; el último instante es exactamente TiempoTotal.
                double t0 = i * dt;
                double t1 = (i + 1 == n - 1) ? p.TiempoTotal : (i + 1) * dt;

                // La fuerza es un pulso rectangular: discontinua en t = DuracionFuerza.
                // Si esa discontinuidad cae DENTRO del paso, el paso se parte en dos para
                // que RK4 nunca integre a través de un salto de F(t). Sin esto el método
                // pierde su orden 4 y se comporta como uno de orden 1 cerca del salto.
                double tc = p.DuracionFuerza;
                if (t0 < tc && tc < t1)
                {
                    x = PasoRK4(x, t0, tc - t0, p);
                    x = PasoRK4(x, tc, t1 - tc, p);
                }
                else
                {
                    x = PasoRK4(x, t0, t1 - t0, p);
                }

                if (!EsFinito(x))
                    throw new InvalidOperationException(string.Format(
                        System.Globalization.CultureInfo.InvariantCulture,
                        "La integración produjo valores no finitos en t = {0:G6} s. Revise los parámetros.", t1));

                Guardar(r, i + 1, t1, x, p);
            }

            r.Est1 = Analizar(r.Y1, r.T);
            r.Est2 = Analizar(r.Y2, r.T);
            r.Est3 = Analizar(r.Y3, r.T);
            return r;
        }

        // ------------------------------------------------------------------ RK4

        /// <summary>
        /// Un paso de Runge-Kutta clásico de longitud h desde (t, x):
        ///   k1 = f(x)               k2 = f(x + h/2·k1)
        ///   k3 = f(x + h/2·k2)      k4 = f(x + h·k3)
        ///   x ← x + h/6·(k1 + 2k2 + 2k3 + k4)
        /// La fuerza es constante dentro de cada (sub)paso, porque el paso nunca cruza
        /// la discontinuidad; se evalúa en el punto medio para no depender del valor
        /// que toma F(t) justo en el instante del salto.
        /// </summary>
        private static double[] PasoRK4(double[] x, double t, double h, ParametrosSimulacion p)
        {
            double F = Fuerza(t + h / 2.0, p);

            double[] k1 = Derivada(x, F, p);
            double[] k2 = Derivada(Sumar(x, h / 2.0, k1), F, p);
            double[] k3 = Derivada(Sumar(x, h / 2.0, k2), F, p);
            double[] k4 = Derivada(Sumar(x, h, k3), F, p);

            var siguiente = new double[N_ESTADOS];
            for (int j = 0; j < N_ESTADOS; j++)
                siguiente[j] = x[j] + h / 6.0 * (k1[j] + 2.0 * k2[j] + 2.0 * k3[j] + k4[j]);
            return siguiente;
        }

        /// <summary>
        /// Lado derecho del sistema de primer orden x' = f(x, F) (paso E4).
        /// Como M es diagonal, M⁻¹ se aplica dividiendo cada ecuación por su masa.
        /// </summary>
        private static double[] Derivada(double[] x, double F, ParametrosSimulacion p)
        {
            double y1 = x[0], y2 = x[1], y3 = x[2], v1 = x[3], v2 = x[4], v3 = x[5];

            double a1 = (F - p.B1 * v1 - (p.K1 + p.K2) * y1 + p.K2 * y3) / p.M1;
            double a2 = (  - (p.B2 + p.B3) * v2 + p.B3 * v3 - p.K4 * y2) / p.M2;
            double a3 = (    p.B3 * v2 - p.B3 * v3 + p.K2 * y1 - (p.K2 + p.K3) * y3) / p.M3;

            return new double[] { v1, v2, v3, a1, a2, a3 };
        }

        /// <summary>
        /// Pulso rectangular sobre m1: F(t) = A si 0 ≤ t &lt; DuracionFuerza, 0 en otro caso.
        /// Si el pulso cubre toda la simulación (DuracionFuerza = TiempoTotal) se considera
        /// activo también en el último instante, para que la tabla no muestre un salto falso.
        /// </summary>
        private static double Fuerza(double t, ParametrosSimulacion p)
        {
            bool activa = t >= 0 && (t < p.DuracionFuerza || p.DuracionFuerza >= p.TiempoTotal);
            return activa ? p.Amplitud : 0.0;
        }

        /// <summary>Devuelve x + h·k (C# no sobrecarga + para double[]).</summary>
        private static double[] Sumar(double[] x, double h, double[] k)
        {
            var r = new double[N_ESTADOS];
            for (int j = 0; j < N_ESTADOS; j++) r[j] = x[j] + h * k[j];
            return r;
        }

        private static void Guardar(ResultadoSimulacion r, int i, double t, double[] x, ParametrosSimulacion p)
        {
            r.T[i] = t;
            r.F[i] = Fuerza(t, p);
            r.Y1[i] = x[0]; r.Y2[i] = x[1]; r.Y3[i] = x[2];
            r.V1[i] = x[3]; r.V2[i] = x[4]; r.V3[i] = x[5];
        }

        private static bool EsFinito(double[] x)
        {
            for (int j = 0; j < x.Length; j++)
                if (double.IsNaN(x[j]) || double.IsInfinity(x[j])) return false;
            return true;
        }

        // ---------------------------------------------------------- estadísticas

        /// <summary>
        /// Máximo positivo, mínimo negativo, máximo absoluto y su instante (paso E7),
        /// en un solo recorrido. Se inicializa con y[0] y NO con 0: si una masa nunca
        /// supera su equilibrio, inicializar en 0 reportaría un máximo que no ocurrió.
        /// </summary>
        private static EstadisticaMasa Analizar(double[] y, double[] t)
        {
            var e = new EstadisticaMasa
            {
                MaxPositivo = y[0], MinNegativo = y[0],
                MaxAbsoluto = Math.Abs(y[0]), TiempoMaxAbsoluto = t[0]
            };
            for (int i = 1; i < y.Length; i++)
            {
                if (y[i] > e.MaxPositivo) e.MaxPositivo = y[i];
                if (y[i] < e.MinNegativo) e.MinNegativo = y[i];
                if (Math.Abs(y[i]) > e.MaxAbsoluto)
                {
                    e.MaxAbsoluto = Math.Abs(y[i]);
                    e.TiempoMaxAbsoluto = t[i];
                }
            }
            return e;
        }
    }
}
