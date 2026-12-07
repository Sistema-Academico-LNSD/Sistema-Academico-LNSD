using ProyectoLNSD_WApp.BLL.Email;

namespace ProyectoLNSD_WApp.Utilidades
{
    /// <summary>
    /// Se usa cuando no hay SMTP configurado: en lugar de enviar el correo de recuperación,
    /// escribe el enlace en el log (ventana de salida de Visual Studio o "Secuencia de registro" en Azure).
    /// </summary>
    public class CorreoEnLog : IEmailService
    {
        private readonly ILogger<CorreoEnLog> _logger;

        public CorreoEnLog(ILogger<CorreoEnLog> logger)
        {
            _logger = logger;
        }

        public Task EnviarCorreoRecuperacion(string correoDestino, string nombreDestino, string enlaceRecuperacion)
        {
            _logger.LogWarning(
                "SMTP no configurado. Correo de recuperación NO enviado a {Correo} ({Nombre}). Enlace: {Enlace}",
                correoDestino, nombreDestino, enlaceRecuperacion);

            return Task.CompletedTask;
        }
    }
}
