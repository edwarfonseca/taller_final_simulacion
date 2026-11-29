using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SimuladorTresMasas.Modelo;

namespace SimuladorTresMasas.Pruebas
{
    /// <summary>
    /// Pruebas de verificación del motor (Parte 1 — Edwar).
    /// Ejecutar:  SimuladorTresMasas.Pruebas.exe [carpeta_para_exportar_csv]
    /// Código de salida = número de pruebas fallidas (0 = todo correcto).
    /// </summary>
    internal static class Program
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static int _ok, _fallos;

        // Solución analítica exacta del caso §5.1 (exponencial de la matriz de estado,
        // calculada aparte con NumPy). Sirve de referencia independiente del RK4.
        private static readonly double[] TiemposExactos = { 0.25, 0.5, 1.0, 2.5, 5.0 };
        private static readonly double[,] YExacta =
        {
            {  7.717643181984e-02,  5.163859937467e-03, 4.038581528495e-02 },
            {  6.231214064473e-02, -5.262305440729e-04, 1.380730043195e-02 },
            {  2.028945876828e-03,  1.063401983222e-02, 2.644092412926e-02 },
            { -1.007035427851e-03,  3.717058143680e-03, 1.574082010906e-03 },
            {  1.779223268488e-03,  1.519199318674e-03, 1.481398309092e-03 },
        };

        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Verificación del motor — Sistema de 3 masas (fuerza sobre m1) ===\n");

            PruebaFrecuenciasNaturales();
            PruebaCasoReferencia();
            PruebaOrdenConvergencia();
            PruebaDiscontinuidadFueraDeMalla();
            PruebaEstadoEstacionario();
            PruebaSinEstado();
            PruebaFactorEscala();
            PruebaLinealidad();
            PruebaEnergiaSinAmortiguamiento();
            PruebaDisipacionConAmortiguamiento();
            PruebaEstadisticasConsistentes();
            PruebaValidacion();
            PruebaRendimiento();

            if (args.Length > 0) ExportarCsv(args[0]);

            Console.WriteLine();
            Console.WriteLine(string.Format("Resultado: {0} correctas, {1} fallidas.", _ok, _fallos));
            return _fallos;
        }

        // ------------------------------------------------------------------ pruebas

        private static void PruebaFrecuenciasNaturales()
        {
            Titulo("Frecuencias naturales (valores propios de M⁻¹K)");
            double[] w = AnalisisModal.FrecuenciasNaturales(ParametrosSimulacion.PorDefecto());
            Console.WriteLine(string.Format(Inv, "   ω = [{0:F4}, {1:F4}, {2:F4}] rad/s  →  f = [{3:F3}, {4:F3}, {5:F3}] Hz",
                w[0], w[1], w[2], w[0] / (2 * Math.PI), w[1] / (2 * Math.PI), w[2] / (2 * Math.PI)));
            Cerca("ω1 = √80", w[0], Math.Sqrt(80), 1e-10);
            Cerca("ω2 = 10", w[1], 10.0, 1e-10);
            Cerca("ω3 = √325", w[2], Math.Sqrt(325), 1e-10);

            var p = ParametrosSimulacion.PorDefecto();
            Console.WriteLine(string.Format(Inv, "   Muestras recomendadas (dt ≤ T_min/20): {0}   mínimas por estabilidad: {1}",
                AnalisisModal.MuestrasRecomendadas(p), AnalisisModal.MuestrasMinimasEstabilidad(p)));
        }

        private static void PruebaCasoReferencia()
        {
            Titulo("Caso de referencia §5.1 (dt = 0.0025 s) frente a la solución exacta");
            var r = Simulador.Ejecutar(ParametrosSimulacion.PorDefecto());
            Igual("longitud de los arreglos = 2001", r.T.Length == 2001 && r.Y3.Length == 2001 && r.F.Length == 2001);
            Cerca("T[último] = 5.0 s", r.T[r.T.Length - 1], 5.0, 0);

            Console.WriteLine("   Masa   Máx. positivo   Mín. negativo   Máx. absoluto   t(máx. abs.)");
            var est = new[] { r.Est1, r.Est2, r.Est3 };
            for (int i = 0; i < 3; i++)
                Console.WriteLine(string.Format(Inv, "   y{0}    {1,13:E4}   {2,13:E4}   {3,13:E4}   {4,8:F4} s",
                    i + 1, est[i].MaxPositivo, est[i].MinNegativo, est[i].MaxAbsoluto, est[i].TiempoMaxAbsoluto));

            // Valores exactos muestreados en la misma malla (NumPy, expm).
            Cerca("y1 máx. positivo", r.Est1.MaxPositivo, 7.911174948e-02, 1e-7);
            Cerca("y1 mín. negativo", r.Est1.MinNegativo, -5.125150377e-02, 1e-7);
            Cerca("y2 máx. positivo", r.Est2.MaxPositivo, 1.647908923e-02, 1e-7);
            Cerca("y2 mín. negativo", r.Est2.MinNegativo, -1.307074505e-02, 1e-7);
            Cerca("y3 máx. positivo", r.Est3.MaxPositivo, 5.492504963e-02, 1e-7);
            Cerca("y3 mín. negativo", r.Est3.MinNegativo, -3.020034637e-02, 1e-7);
            Cerca("t del máx. abs. de y1", r.Est1.TiempoMaxAbsoluto, 0.2200, 1e-9);
            Cerca("t del máx. abs. de y2", r.Est2.TiempoMaxAbsoluto, 1.0850, 1e-9);
            Cerca("t del máx. abs. de y3", r.Est3.TiempoMaxAbsoluto, 0.3325, 1e-9);

            double errMax = 0;
            for (int k = 0; k < TiemposExactos.Length; k++)
            {
                int i = (int)Math.Round(TiemposExactos[k] / 0.0025);
                errMax = Math.Max(errMax, Math.Abs(r.Y1[i] - YExacta[k, 0]));
                errMax = Math.Max(errMax, Math.Abs(r.Y2[i] - YExacta[k, 1]));
                errMax = Math.Max(errMax, Math.Abs(r.Y3[i] - YExacta[k, 2]));
            }
            Console.WriteLine(string.Format(Inv, "   Error máximo frente a la solución exacta en 5 instantes: {0:E2} m", errMax));
            Igual("error frente a la solución exacta < 1e-7 m", errMax < 1e-7);
        }

        private static void PruebaOrdenConvergencia()
        {
            Titulo("Orden de convergencia de RK4 (error global ∝ dt⁴)");
            int[] ns = { 251, 501, 1001, 2001 };
            double[] errores = new double[ns.Length];
            int[] puntos = { 1, 2, 3, 4 };   // t = 0.5, 1.0, 2.5, 5.0 (están en todas las mallas)
            for (int a = 0; a < ns.Length; a++)
            {
                var p = ParametrosSimulacion.PorDefecto();
                p.NumeroMuestras = ns[a];
                var r = Simulador.Ejecutar(p);
                double dt = p.TiempoTotal / (ns[a] - 1);
                double e = 0;
                foreach (int k in puntos)
                {
                    int i = (int)Math.Round(TiemposExactos[k] / dt);
                    e = Math.Max(e, Math.Abs(r.Y1[i] - YExacta[k, 0]));
                    e = Math.Max(e, Math.Abs(r.Y2[i] - YExacta[k, 1]));
                    e = Math.Max(e, Math.Abs(r.Y3[i] - YExacta[k, 2]));
                }
                errores[a] = e;
                string orden = a == 0 ? "" : string.Format(Inv, "   orden observado = {0:F2}", Math.Log(errores[a - 1] / e, 2));
                Console.WriteLine(string.Format(Inv, "   N = {0,5}  dt = {1:F5} s  error = {2:E3} m{3}", ns[a], dt, e, orden));
            }
            double ordenFinal = Math.Log(errores[1] / errores[2], 2);
            Igual("orden observado entre 3.7 y 4.3", ordenFinal > 3.7 && ordenFinal < 4.3);
        }

        private static void PruebaDiscontinuidadFueraDeMalla()
        {
            Titulo("Fuerza que se apaga entre dos muestras (Tf = 0.5013 s)");
            // Sin partir el paso en la discontinuidad, el orden caería a 1 (cociente ≈ 2).
            // Con el paso partido, las diferencias sucesivas deben dividirse por ≈ 16.
            var ys = new List<double>();
            foreach (int n in new[] { 501, 1001, 2001 })
            {
                var p = ParametrosSimulacion.PorDefecto();
                p.DuracionFuerza = 0.5013;
                p.NumeroMuestras = n;
                var r = Simulador.Ejecutar(p);
                int i = (int)Math.Round(2.5 / (p.TiempoTotal / (n - 1)));
                ys.Add(r.Y1[i]);
            }
            double d1 = Math.Abs(ys[0] - ys[1]), d2 = Math.Abs(ys[1] - ys[2]);
            Console.WriteLine(string.Format(Inv, "   |y(501) − y(1001)| = {0:E3}   |y(1001) − y(2001)| = {1:E3}   cociente = {2:F1}", d1, d2, d1 / d2));
            Igual("cociente de diferencias ≈ 16 (orden 4 conservado)", d1 / d2 > 12);
        }

        private static void PruebaEstadoEstacionario()
        {
            Titulo("Estado estacionario §5.2 (fuerza constante durante toda la simulación)");
            var p = ParametrosSimulacion.PorDefecto();
            p.TiempoTotal = 40.0;
            p.DuracionFuerza = 40.0;
            p.NumeroMuestras = 16001;
            var r = Simulador.Ejecutar(p);
            int u = r.T.Length - 1;
            // Solución estática K·y = f:  y1 = A(k2+k3)/S,  y2 = 0,  y3 = A·k2/S,  S = k1k2 + k1k3 + k2k3
            double S = p.K1 * p.K2 + p.K1 * p.K3 + p.K2 * p.K3;
            Console.WriteLine(string.Format(Inv, "   y(40 s) = [{0:F6}, {1:E2}, {2:F6}] m", r.Y1[u], r.Y2[u], r.Y3[u]));
            Cerca("y1 → A(k2+k3)/S = 0.053846", r.Y1[u], p.Amplitud * (p.K2 + p.K3) / S, 1e-7);
            Cerca("y2 → 0 (m2 solo se une por el amortiguador b3)", r.Y2[u], 0.0, 1e-7);
            Cerca("y3 → A·k2/S = 0.023077", r.Y3[u], p.Amplitud * p.K2 / S, 1e-7);
            Cerca("F(t) se reporta activa también en el último instante", r.F[u], p.Amplitud, 0);
        }

        private static void PruebaSinEstado()
        {
            Titulo("Re-ejecución sin reiniciar (paso E8: el simulador no guarda estado)");
            var p = ParametrosSimulacion.PorDefecto();
            var a = Simulador.Ejecutar(p);
            var b = Simulador.Ejecutar(p);
            Igual("dos corridas iguales dan arreglos idénticos", Identicos(a, b));
            Igual("cada corrida crea arreglos nuevos (no comparten memoria)", !ReferenceEquals(a.Y1, b.Y1));

            var q = p.Copiar();
            q.M1 = 3.0; q.K2 = 60.0; q.NumeroMuestras = 1501;
            var c = Simulador.Ejecutar(q);
            Igual("con parámetros distintos el resultado cambia", c.T.Length == 1501 && Math.Abs(c.Est1.MaxAbsoluto - a.Est1.MaxAbsoluto) > 1e-4);

            var d = Simulador.Ejecutar(p);
            Igual("al volver a los parámetros originales no quedan residuos", Identicos(a, d));
            Igual("Ejecutar no modifica los parámetros recibidos", p.M1 == 1.0 && p.NumeroMuestras == 2001);
        }

        private static void PruebaFactorEscala()
        {
            Titulo("El factor de escala no entra al cálculo");
            var p1 = ParametrosSimulacion.PorDefecto(); p1.FactorEscala = 1;
            var p2 = ParametrosSimulacion.PorDefecto(); p2.FactorEscala = 500;
            Igual("factor 1 y factor 500 dan exactamente los mismos números", Identicos(Simulador.Ejecutar(p1), Simulador.Ejecutar(p2)));
        }

        private static void PruebaLinealidad()
        {
            Titulo("Linealidad: duplicar la fuerza duplica la respuesta");
            var p = ParametrosSimulacion.PorDefecto();
            var a = Simulador.Ejecutar(p);
            p.Amplitud = 20;
            var b = Simulador.Ejecutar(p);
            double e = 0;
            for (int i = 0; i < a.T.Length; i++)
                e = Math.Max(e, Math.Max(Math.Abs(b.Y1[i] - 2 * a.Y1[i]), Math.Max(Math.Abs(b.Y2[i] - 2 * a.Y2[i]), Math.Abs(b.Y3[i] - 2 * a.Y3[i]))));
            Igual("y(2A) = 2·y(A)", e < 1e-14);
        }

        private static void PruebaEnergiaSinAmortiguamiento()
        {
            Titulo("Sin amortiguamiento la energía se conserva (oscilación sostenida)");
            var p = ParametrosSimulacion.PorDefecto();
            p.B1 = p.B2 = p.B3 = 0;
            p.TiempoTotal = 20; p.NumeroMuestras = 8001;
            var r = Simulador.Ejecutar(p);
            int i0 = (int)Math.Ceiling(p.DuracionFuerza / (p.TiempoTotal / (p.NumeroMuestras - 1)));
            double e0 = Energia(r, i0, p), deriva = 0;
            for (int i = i0; i < r.T.Length; i++) deriva = Math.Max(deriva, Math.Abs(Energia(r, i, p) - e0) / e0);
            Console.WriteLine(string.Format(Inv, "   E(t ≥ Tf) = {0:E6} J, deriva relativa máxima = {1:E2}", e0, deriva));
            Igual("deriva relativa de energía < 1e-6 en 20 s", deriva < 1e-6);
            Igual("la amplitud no decae (máx. abs. después de 15 s > 50 % del global)",
                MaxAbs(r.Y1, r.T, 15.0) > 0.5 * r.Est1.MaxAbsoluto);
        }

        private static void PruebaDisipacionConAmortiguamiento()
        {
            Titulo("Con amortiguamiento la energía solo disminuye después de apagar la fuerza");
            var p = ParametrosSimulacion.PorDefecto();
            var r = Simulador.Ejecutar(p);
            int i0 = 200;   // t = 0.5 s
            bool monotona = true;
            for (int i = i0 + 1; i < r.T.Length; i++)
                if (Energia(r, i, p) > Energia(r, i - 1, p) * (1 + 1e-12)) { monotona = false; break; }
            Console.WriteLine(string.Format(Inv, "   E(0.5 s) = {0:E4} J  →  E(5 s) = {1:E4} J", Energia(r, i0, p), Energia(r, r.T.Length - 1, p)));
            Igual("E(t) no crece para t ≥ Tf", monotona);
        }

        private static void PruebaEstadisticasConsistentes()
        {
            Titulo("Coherencia de las estadísticas de desplazamiento (Actividad 6)");
            var r = Simulador.Ejecutar(ParametrosSimulacion.PorDefecto());
            bool ok = true;
            foreach (var par in new[] { Tuple.Create(r.Y1, r.Est1), Tuple.Create(r.Y2, r.Est2), Tuple.Create(r.Y3, r.Est3) })
            {
                var y = par.Item1; var e = par.Item2;
                ok &= e.MaxPositivo == y.Max() && e.MinNegativo == y.Min();
                ok &= e.MaxAbsoluto == Math.Max(Math.Abs(e.MaxPositivo), Math.Abs(e.MinNegativo));
                int i = Array.IndexOf(r.T, e.TiempoMaxAbsoluto);
                ok &= i >= 0 && Math.Abs(y[i]) == e.MaxAbsoluto;
            }
            Igual("máx./mín./máx. abs./instante consistentes con los arreglos", ok);
        }

        private static void PruebaValidacion()
        {
            Titulo("Validación de entradas (paso E6)");
            var def = ParametrosSimulacion.PorDefecto();
            Igual("parámetros por defecto: sin errores", Validador.Validar(def).Count == 0);
            Igual("parámetros por defecto: sin advertencias", Validador.Advertencias(def).Count == 0);
            Igual("parámetros nulos: error", Validador.Validar(null).Count > 0);

            var invalidos = new List<Tuple<string, Action<ParametrosSimulacion>>>
            {
                Tuple.Create<string, Action<ParametrosSimulacion>>("m1 = 0", q => q.M1 = 0),
                Tuple.Create<string, Action<ParametrosSimulacion>>("m2 < 0", q => q.M2 = -1),
                Tuple.Create<string, Action<ParametrosSimulacion>>("m3 = NaN", q => q.M3 = double.NaN),
                Tuple.Create<string, Action<ParametrosSimulacion>>("k1 < 0", q => q.K1 = -5),
                Tuple.Create<string, Action<ParametrosSimulacion>>("k1 = k2 = k3 = k4 = 0", q => { q.K1 = q.K2 = q.K3 = q.K4 = 0; }),
                Tuple.Create<string, Action<ParametrosSimulacion>>("b3 < 0", q => q.B3 = -0.1),
                Tuple.Create<string, Action<ParametrosSimulacion>>("b1 = +Infinito", q => q.B1 = double.PositiveInfinity),
                Tuple.Create<string, Action<ParametrosSimulacion>>("tiempo total = 0", q => q.TiempoTotal = 0),
                Tuple.Create<string, Action<ParametrosSimulacion>>("N muestras = 1", q => q.NumeroMuestras = 1),
                Tuple.Create<string, Action<ParametrosSimulacion>>("N muestras > máximo", q => q.NumeroMuestras = Validador.MaximoMuestras + 1),
                Tuple.Create<string, Action<ParametrosSimulacion>>("duración de la fuerza < 0", q => q.DuracionFuerza = -0.1),
                Tuple.Create<string, Action<ParametrosSimulacion>>("duración de la fuerza > tiempo total", q => q.DuracionFuerza = 6),
                Tuple.Create<string, Action<ParametrosSimulacion>>("factor de escala = 0", q => q.FactorEscala = 0),
                Tuple.Create<string, Action<ParametrosSimulacion>>("N = 20 (RK4 inestable)", q => q.NumeroMuestras = 20),
                Tuple.Create<string, Action<ParametrosSimulacion>>("m3 = 1e-4 con b3 = 4 (sistema rígido)", q => q.M3 = 1e-4),
            };
            foreach (var caso in invalidos)
            {
                var q = ParametrosSimulacion.PorDefecto();
                caso.Item2(q);
                var errores = Validador.Validar(q);
                Igual("rechaza " + caso.Item1 + (errores.Count > 0 ? "  → «" + errores[0] + "»" : ""), errores.Count > 0);
            }

            var avisos = new List<Tuple<string, Action<ParametrosSimulacion>>>
            {
                Tuple.Create<string, Action<ParametrosSimulacion>>("k2 = 0", q => q.K2 = 0),
                Tuple.Create<string, Action<ParametrosSimulacion>>("N = 100 (dt grande)", q => q.NumeroMuestras = 100),
                Tuple.Create<string, Action<ParametrosSimulacion>>("b1 = b2 = b3 = 0", q => { q.B1 = q.B2 = q.B3 = 0; }),
                Tuple.Create<string, Action<ParametrosSimulacion>>("amplitud = 0", q => q.Amplitud = 0),
            };
            foreach (var caso in avisos)
            {
                var q = ParametrosSimulacion.PorDefecto();
                caso.Item2(q);
                var adv = Validador.Advertencias(q);
                Igual("permite " + caso.Item1 + " con advertencia" + (adv.Count > 0 ? "  → «" + adv[0] + "»" : ""),
                    Validador.Validar(q).Count == 0 && adv.Count > 0);
            }

            bool lanzo = false;
            try { var q = ParametrosSimulacion.PorDefecto(); q.M1 = 0; Simulador.Ejecutar(q); }
            catch (ArgumentException) { lanzo = true; }
            Igual("Ejecutar con parámetros inválidos lanza ArgumentException (no NaN silenciosos)", lanzo);
        }

        private static void PruebaRendimiento()
        {
            Titulo("Rendimiento (informativo)");
            var p = ParametrosSimulacion.PorDefecto();
            p.NumeroMuestras = 200001;
            var sw = Stopwatch.StartNew();
            Simulador.Ejecutar(p);
            sw.Stop();
            Console.WriteLine(string.Format(Inv, "   200 001 muestras en {0} ms", sw.ElapsedMilliseconds));
            Igual("200 001 muestras en menos de 5 s", sw.ElapsedMilliseconds < 5000);
        }

        // ------------------------------------------------------------ exportación

        private static void ExportarCsv(string carpeta)
        {
            Directory.CreateDirectory(carpeta);
            Escribir(Path.Combine(carpeta, "caso_referencia.csv"), Simulador.Ejecutar(ParametrosSimulacion.PorDefecto()));
            var p = ParametrosSimulacion.PorDefecto();
            p.TiempoTotal = 10; p.DuracionFuerza = 10; p.NumeroMuestras = 4001;
            Escribir(Path.Combine(carpeta, "estado_estacionario.csv"), Simulador.Ejecutar(p));
            Console.WriteLine("\nCSV exportados en: " + Path.GetFullPath(carpeta));
        }

        private static void Escribir(string ruta, ResultadoSimulacion r)
        {
            var sb = new StringBuilder("i,t,F,y1,y2,y3,v1,v2,v3\n");
            for (int i = 0; i < r.T.Length; i++)
                sb.AppendLine(string.Format(Inv, "{0},{1:R},{2:R},{3:R},{4:R},{5:R},{6:R},{7:R},{8:R}",
                    i, r.T[i], r.F[i], r.Y1[i], r.Y2[i], r.Y3[i], r.V1[i], r.V2[i], r.V3[i]));
            File.WriteAllText(ruta, sb.ToString());
        }

        // -------------------------------------------------------------- utilidades

        private static double Energia(ResultadoSimulacion r, int i, ParametrosSimulacion p)
        {
            double cin = 0.5 * (p.M1 * r.V1[i] * r.V1[i] + p.M2 * r.V2[i] * r.V2[i] + p.M3 * r.V3[i] * r.V3[i]);
            double d13 = r.Y1[i] - r.Y3[i];
            double pot = 0.5 * (p.K1 * r.Y1[i] * r.Y1[i] + p.K4 * r.Y2[i] * r.Y2[i] + p.K2 * d13 * d13 + p.K3 * r.Y3[i] * r.Y3[i]);
            return cin + pot;
        }

        private static double MaxAbs(double[] y, double[] t, double desde)
        {
            double m = 0;
            for (int i = 0; i < y.Length; i++) if (t[i] >= desde) m = Math.Max(m, Math.Abs(y[i]));
            return m;
        }

        private static bool Identicos(ResultadoSimulacion a, ResultadoSimulacion b)
        {
            return a.T.SequenceEqual(b.T) && a.F.SequenceEqual(b.F) &&
                   a.Y1.SequenceEqual(b.Y1) && a.Y2.SequenceEqual(b.Y2) && a.Y3.SequenceEqual(b.Y3) &&
                   a.V1.SequenceEqual(b.V1) && a.V2.SequenceEqual(b.V2) && a.V3.SequenceEqual(b.V3);
        }

        private static void Titulo(string t) { Console.WriteLine("\n▸ " + t); }

        private static void Cerca(string nombre, double valor, double esperado, double tol)
        {
            bool ok = Math.Abs(valor - esperado) <= tol;
            Igual(string.Format(Inv, "{0}  (obtenido {1:G9}, esperado {2:G9})", nombre, valor, esperado), ok);
        }

        private static void Igual(string nombre, bool ok)
        {
            if (ok) _ok++; else _fallos++;
            Console.WriteLine((ok ? "   [OK]    " : "   [FALLA] ") + nombre);
        }
    }
}
