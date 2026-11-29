namespace SimuladorTresMasas.Modelo
{
    /// <summary>
    /// Entradas del simulador. Contrato congelado con la interfaz (Form1):
    /// no cambiar nombres ni tipos de los campos sin avisar.
    ///
    /// Topología (ver roadmap §0.2):
    ///   k1 ∥ b1 : techo ↔ m1        k4 ∥ b2 : techo ↔ m2
    ///   k2      : m1 ↔ m3           b3      : m2 ↔ m3
    ///   k3      : m3 ↔ piso
    /// La fuerza F(t) actúa únicamente sobre m1 (masa asignada al grupo: M1).
    /// </summary>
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

        /// <summary>
        /// Caso de prueba de referencia (roadmap §5.1). Útil como valores por
        /// defecto del formulario y para las pruebas del motor.
        /// </summary>
        public static ParametrosSimulacion PorDefecto()
        {
            return new ParametrosSimulacion
            {
                M1 = 1.0, M2 = 1.5, M3 = 2.0,
                K1 = 100.0, K2 = 150.0, K3 = 200.0, K4 = 120.0,
                B1 = 2.0, B2 = 3.0, B3 = 4.0,
                Amplitud = 10.0,
                DuracionFuerza = 0.5,
                TiempoTotal = 5.0,
                NumeroMuestras = 2001,
                FactorEscala = 500.0
            };
        }

        /// <summary>Copia independiente (para comparar corridas sin compartir estado).</summary>
        public ParametrosSimulacion Copiar()
        {
            return (ParametrosSimulacion)MemberwiseClone();
        }
    }
}
