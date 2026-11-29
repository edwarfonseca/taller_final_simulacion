namespace SimuladorTresMasas.Modelo
{
    /// <summary>
    /// Salida del simulador. Todos los arreglos tienen longitud NumeroMuestras
    /// y comparten el índice i: el valor i corresponde al instante T[i].
    /// </summary>
    public class ResultadoSimulacion
    {
        public double[] T;                   // tiempo (s)
        public double[] F;                   // fuerza aplicada sobre m1 (N)
        public double[] Y1, Y2, Y3;          // desplazamientos (m)
        public double[] V1, V2, V3;          // velocidades (m/s, útiles para depurar)
        public EstadisticaMasa Est1, Est2, Est3;
    }
}
