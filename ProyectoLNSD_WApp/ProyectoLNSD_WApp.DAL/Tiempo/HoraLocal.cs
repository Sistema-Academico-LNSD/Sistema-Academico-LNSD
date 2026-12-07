namespace ProyectoLNSD_WApp.DAL.Tiempo
{
    /// <summary>
    /// Hora oficial del sistema: la de Costa Rica (UTC-6) sin importar la zona horaria del servidor. 
    /// En la nube los servidores trabajan en UTC, así que DateTime.Now devolvería la hora equivocada después de las 6pm
    /// </summary>
    public static class HoraLocal
    {
        private static readonly TimeZoneInfo Zona = BuscarZona();

        /// <summary>Fecha y hora actual en Costa Rica.</summary>
        public static DateTime Ahora => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zona);

        /// <summary>Fecha de hoy en Costa Rica (a medianoche), para comparar con DateTime.</summary>
        public static DateTime FechaHoy => Ahora.Date;

        /// <summary>Fecha de hoy en Costa Rica, para comparar con DateOnly.</summary>
        public static DateOnly Hoy => DateOnly.FromDateTime(Ahora);

        private static TimeZoneInfo BuscarZona()
        {
            // Nombre IANA (Linux y Windows con ICU) o nombre de Windows
            foreach (string id in new[] { "America/Costa_Rica", "Central America Standard Time" })
            {
                if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zona))
                    return zona;
            }

            // Costa Rica no tiene horario de verano: UTC-6 fijo
            return TimeZoneInfo.CreateCustomTimeZone("Costa Rica", TimeSpan.FromHours(-6), "Costa Rica", "Costa Rica");
        }
    }
}
