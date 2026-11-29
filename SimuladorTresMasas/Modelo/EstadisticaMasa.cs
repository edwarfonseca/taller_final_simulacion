namespace SimuladorTresMasas.Modelo
{
    /// <summary>
    /// Desplazamientos característicos de una masa durante la simulación (Actividad 6).
    /// Todos en metros, medidos desde el equilibrio estático (y positivo hacia abajo).
    /// </summary>
    public class EstadisticaMasa
    {
        public double MaxPositivo;           // m  (mayor valor de y alcanzado)
        public double MinNegativo;           // m  (menor valor de y alcanzado)
        public double MaxAbsoluto;           // m  (mayor |y|)
        public double TiempoMaxAbsoluto;     // s  (instante en que ocurre MaxAbsoluto)
    }
}
