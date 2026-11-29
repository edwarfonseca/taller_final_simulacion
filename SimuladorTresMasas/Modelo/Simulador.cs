using System;

namespace SimuladorTresMasas.Modelo
{
    public static class Simulador
    {
        // STUB temporal: reemplazar por RK4. Permite que David trabaje desde ya.
        // Devuelve tres senos amortiguados con las longitudes correctas y las
        // estadísticas calculadas, respetando el contrato de ResultadoSimulacion.
        public static ResultadoSimulacion Ejecutar(ParametrosSimulacion p)
        {
            int n = p.NumeroMuestras;
            double dt = p.TiempoTotal / (n - 1);
            var r = new ResultadoSimulacion
            {
                T = new double[n], F = new double[n],
                Y1 = new double[n], Y2 = new double[n], Y3 = new double[n],
                V1 = new double[n], V2 = new double[n], V3 = new double[n]
            };
            for (int i = 0; i < n; i++)
            {
                double t = i * dt;
                r.T[i] = t;
                r.F[i] = (t < p.DuracionFuerza) ? p.Amplitud : 0.0;
                r.Y1[i] = 0.08 * Math.Exp(-0.5 * t) * Math.Sin(2 * Math.PI * 1.4 * t);
                r.Y2[i] = 0.02 * Math.Exp(-0.4 * t) * Math.Sin(2 * Math.PI * 1.6 * t);
                r.Y3[i] = 0.05 * Math.Exp(-0.6 * t) * Math.Sin(2 * Math.PI * 2.9 * t);
            }
            r.Est1 = Analizar(r.Y1, r.T);
            r.Est2 = Analizar(r.Y2, r.T);
            r.Est3 = Analizar(r.Y3, r.T);
            return r;
        }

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
