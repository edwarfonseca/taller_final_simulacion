using System;
using System.Collections.Generic;
using System.Globalization;

namespace SimuladorTresMasas.Modelo
{
    /// <summary>
    /// Validación de entradas (roadmap, paso E6).
    ///
    /// Distingue dos niveles:
    ///  • Validar(p)      → ERRORES: configuraciones inválidas o que impiden simular.
    ///                      Lista vacía = se puede simular.
    ///  • Advertencias(p) → situaciones físicamente válidas pero inusuales o con
    ///                      resultados poco confiables. No impiden simular.
    ///
    /// Criterio: k = 0 se PERMITE pero se advierte (un resorte ausente es físico),
    /// mientras que m = 0 se RECHAZA (división por cero en la aceleración).
    /// </summary>
    public static class Validador
    {
        /// <summary>Límite de memoria razonable para los arreglos de resultados.</summary>
        public const int MaximoMuestras = 1000000;

        /// <summary>Por encima de este valor la tabla y la animación se vuelven lentas.</summary>
        public const int MuestrasAdvertenciaRendimiento = 20000;

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        // Lista vacía = parámetros válidos.
        public static List<string> Validar(ParametrosSimulacion p)
        {
            var errores = new List<string>();
            if (p == null)
            {
                errores.Add("No se recibieron parámetros de simulación.");
                return errores;
            }

            // 1. Todo valor real debe ser un número finito (double.TryParse acepta "NaN" e "Infinity").
            RevisarFinito(errores, "m1", p.M1); RevisarFinito(errores, "m2", p.M2); RevisarFinito(errores, "m3", p.M3);
            RevisarFinito(errores, "k1", p.K1); RevisarFinito(errores, "k2", p.K2);
            RevisarFinito(errores, "k3", p.K3); RevisarFinito(errores, "k4", p.K4);
            RevisarFinito(errores, "b1", p.B1); RevisarFinito(errores, "b2", p.B2); RevisarFinito(errores, "b3", p.B3);
            RevisarFinito(errores, "La amplitud de la fuerza", p.Amplitud);
            RevisarFinito(errores, "La duración de la fuerza", p.DuracionFuerza);
            RevisarFinito(errores, "El tiempo total", p.TiempoTotal);
            RevisarFinito(errores, "El factor de escala", p.FactorEscala);
            if (errores.Count > 0) return errores;   // el resto de reglas supone números finitos

            // 2. Masas: m ≤ 0 divide por cero (o no es física).
            if (p.M1 <= 0) errores.Add("m1 debe ser mayor que cero (una masa nula o negativa no es física y anula la ecuación de movimiento).");
            if (p.M2 <= 0) errores.Add("m2 debe ser mayor que cero (una masa nula o negativa no es física y anula la ecuación de movimiento).");
            if (p.M3 <= 0) errores.Add("m3 debe ser mayor que cero (una masa nula o negativa no es física y anula la ecuación de movimiento).");

            // 3. Rigideces: k < 0 aporta energía y desestabiliza.
            if (p.K1 < 0) errores.Add("k1 no puede ser negativa (un resorte con k < 0 aporta energía y desestabiliza el sistema).");
            if (p.K2 < 0) errores.Add("k2 no puede ser negativa (un resorte con k < 0 aporta energía y desestabiliza el sistema).");
            if (p.K3 < 0) errores.Add("k3 no puede ser negativa (un resorte con k < 0 aporta energía y desestabiliza el sistema).");
            if (p.K4 < 0) errores.Add("k4 no puede ser negativa (un resorte con k < 0 aporta energía y desestabiliza el sistema).");
            if (p.K1 == 0 && p.K2 == 0 && p.K3 == 0 && p.K4 == 0)
                errores.Add("Al menos un resorte debe tener k > 0: sin resortes no hay fuerza de restitución y el sistema deriva sin retornar.");

            // 4. Amortiguamientos: b < 0 produce respuesta divergente.
            if (p.B1 < 0) errores.Add("b1 no puede ser negativo (un amortiguamiento negativo produce una respuesta divergente).");
            if (p.B2 < 0) errores.Add("b2 no puede ser negativo (un amortiguamiento negativo produce una respuesta divergente).");
            if (p.B3 < 0) errores.Add("b3 no puede ser negativo (un amortiguamiento negativo produce una respuesta divergente).");

            // 5. Tiempo, muestras y fuerza.
            if (p.TiempoTotal <= 0) errores.Add("El tiempo total de simulación debe ser mayor que cero.");
            if (p.NumeroMuestras < 2) errores.Add("El número de muestras debe ser al menos 2 (con menos el paso temporal dt = T/(N−1) no está definido).");
            if (p.NumeroMuestras > MaximoMuestras)
                errores.Add(string.Format(Inv, "El número de muestras no puede superar {0} (memoria insuficiente para los resultados).", MaximoMuestras));
            if (p.DuracionFuerza < 0) errores.Add("La duración de la fuerza no puede ser negativa.");
            if (p.TiempoTotal > 0 && p.DuracionFuerza > p.TiempoTotal)
                errores.Add("La duración de la fuerza no puede superar el tiempo total de simulación.");

            // 6. Factor de escala (solo visual): ≤ 0 colapsa o invierte la animación.
            if (p.FactorEscala <= 0) errores.Add("El factor de escala debe ser mayor que cero (solo afecta el dibujo, no el cálculo).");

            // 7. Estabilidad numérica de RK4: solo tiene sentido si lo anterior es válido.
            if (errores.Count == 0)
            {
                double dt = p.TiempoTotal / (p.NumeroMuestras - 1);
                double rho = AnalisisModal.CotaRadioEspectral(p);
                if (rho * dt > AnalisisModal.LimiteEstabilidadRK4)
                {
                    errores.Add(string.Format(Inv,
                        "Con {0} muestras el paso es dt = {1:G4} s, que supera el límite de estabilidad de RK4 " +
                        "para este sistema (dt ≤ {2:G4} s). La solución numérica divergiría: use al menos {3} muestras.",
                        p.NumeroMuestras, dt, AnalisisModal.LimiteEstabilidadRK4 / rho,
                        AnalisisModal.MuestrasMinimasEstabilidad(p)));
                }
            }

            return errores;
        }

        /// <summary>
        /// Avisos que NO impiden simular. Solo se calculan si Validar(p) no tiene errores;
        /// en otro caso devuelve una lista vacía.
        /// </summary>
        public static List<string> Advertencias(ParametrosSimulacion p)
        {
            var avisos = new List<string>();
            if (Validar(p).Count > 0) return avisos;

            // Paso temporal frente a la dinámica más rápida del sistema: dt ≤ T_min / 20.
            double dt = p.TiempoTotal / (p.NumeroMuestras - 1);
            double rho = AnalisisModal.CotaRadioEspectral(p);
            if (rho > 0)
            {
                double tMin = 2.0 * Math.PI / rho;
                double dtRec = tMin / AnalisisModal.PasosPorPeriodoMinimo;
                if (dt > dtRec)
                {
                    avisos.Add(string.Format(Inv,
                        "Con {0} muestras el paso es dt = {1:G4} s; se recomienda dt ≤ T_min/20 = {2:G4} s " +
                        "(T_min = {3:G4} s). Use al menos {4} muestras para resolver la dinámica del sistema.",
                        p.NumeroMuestras, dt, dtRec, tMin, AnalisisModal.MuestrasRecomendadas(p)));
                }
            }

            if (p.NumeroMuestras > MuestrasAdvertenciaRendimiento)
                avisos.Add(string.Format(Inv,
                    "{0} muestras es un número alto: la tabla de resultados y la animación pueden volverse lentas.",
                    p.NumeroMuestras));

            // Resortes ausentes: físicamente válido, pero cambia el comportamiento.
            if (p.K1 == 0) avisos.Add("k1 = 0: m1 no tiene resorte hacia el techo; solo la retiene k2 a través de m3.");
            if (p.K2 == 0) avisos.Add("k2 = 0: m1 queda desconectada de m3; la fuerza aplicada no se transmite a m2 ni a m3.");
            if (p.K3 == 0) avisos.Add("k3 = 0: m3 no tiene resorte hacia el piso.");
            if (p.K4 == 0) avisos.Add("k4 = 0: m2 no tiene resorte de retorno; puede quedar desplazada al final de la simulación.");
            if (p.K1 * p.K2 + p.K1 * p.K3 + p.K2 * p.K3 == 0)
                avisos.Add("Con esta combinación de resortes m1 y m3 no tienen restitución estática: con fuerza sostenida pueden desplazarse sin límite.");

            if (p.B1 == 0 && p.B2 == 0 && p.B3 == 0)
                avisos.Add("Sin amortiguamiento (b1 = b2 = b3 = 0): la oscilación no decae. Es el comportamiento físico esperado.");

            if (p.Amplitud == 0 || p.DuracionFuerza == 0)
                avisos.Add("La fuerza es nula (amplitud o duración igual a cero): el sistema permanece en equilibrio y la respuesta es cero.");

            return avisos;
        }

        private static void RevisarFinito(List<string> errores, string nombre, double valor)
        {
            if (double.IsNaN(valor) || double.IsInfinity(valor))
                errores.Add(nombre + " debe ser un número finito.");
        }
    }
}
