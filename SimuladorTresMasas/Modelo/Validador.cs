using System.Collections.Generic;

namespace SimuladorTresMasas.Modelo
{
    public static class Validador
    {
        // Versión inicial (stub): solo lo indispensable para que el stub no falle.
        // Lista vacía = parámetros válidos.
        public static List<string> Validar(ParametrosSimulacion p)
        {
            var errores = new List<string>();
            if (p == null) { errores.Add("No se recibieron parámetros."); return errores; }
            if (p.M1 <= 0 || p.M2 <= 0 || p.M3 <= 0) errores.Add("Las masas deben ser mayores que cero.");
            if (p.TiempoTotal <= 0) errores.Add("El tiempo total debe ser mayor que cero.");
            if (p.NumeroMuestras < 2) errores.Add("El número de muestras debe ser al menos 2.");
            return errores;
        }
    }
}
