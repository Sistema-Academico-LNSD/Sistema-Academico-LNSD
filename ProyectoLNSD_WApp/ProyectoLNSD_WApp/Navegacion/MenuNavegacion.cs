using System.Globalization;
using System.Security.Claims;
using System.Text;
using ProyectoLNSD_WApp.Authorization;

namespace ProyectoLNSD_WApp.Navegacion
{
    public sealed record MenuItem(
        string Texto,
        string Icono,
        string Controlador,
        string Accion,
        Func<ClaimsPrincipal, bool> Visible,
        bool CoincidirAccion = false);

    /// <summary>
    /// Una sección del menú. Si tiene título se puede plegar y desplegar;
    /// sin título (como "Inicio") se muestra siempre abierta.
    /// </summary>
    public sealed record MenuGrupo(string Titulo, IReadOnlyList<MenuItem> Items)
    {
        public string Id => "menu-" + Slug(Titulo);

        private static string Slug(string texto)
        {
            var sb = new StringBuilder();

            foreach (char c in texto.Normalize(NormalizationForm.FormD).ToLowerInvariant())
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                    continue;

                if (char.IsAsciiLetterOrDigit(c))
                    sb.Append(c);
                else if (sb.Length > 0 && sb[^1] != '-')
                    sb.Append('-');
            }

            return sb.ToString().TrimEnd('-');
        }
    }

    public static class MenuNavegacion
    {
        private static readonly IReadOnlyList<MenuGrupo> Grupos =
        [
            new("", [
                new("Inicio", "bi-house-door", "Home", "Index", _ => true)
            ]),

            new("Mi espacio", [
                new("Mi información", "bi-person-vcard", "MiPerfil", "MiExpediente",
                    u => u.IsInRole(RolesSistema.Estudiante), CoincidirAccion: true),
                new("Mis estudiantes", "bi-people", "MiPerfil", "MisEstudiantes",
                    u => u.IsInRole(RolesSistema.Encargado), CoincidirAccion: true),
                new("Mi perfil docente", "bi-person-video3", "MiPerfil", "Index",
                    u => u.IsInRole(RolesSistema.Docente), CoincidirAccion: true),
                new("Información institucional", "bi-megaphone", "Informativo", "Index",
                    _ => true, CoincidirAccion: true),
                new("Mis notificaciones", "bi-bell", "Notificacion", "Index", _ => true, CoincidirAccion: true),
                new("Material de estudio", "bi-journal-bookmark", "Recurso", "Material",
                    u => u.IsInRole(RolesSistema.Estudiante) && u.TienePermiso("Recursos", "Ver"), CoincidirAccion: true),
                new("Mis recursos", "bi-folder2-open", "Recurso", "Index",
                    u => u.TienePermiso("Recursos", "Crear"), CoincidirAccion: true),
                new("Mi horario", "bi-calendar-week", "Horario", "MiHorario",
                    u => u.IsInRole(RolesSistema.Docente) && u.TienePermiso("Horarios", "Ver"), CoincidirAccion: true),
                new("Mi horario", "bi-calendar-week", "Horario", "PorMatricula",
                    u => u.IsInRole(RolesSistema.Estudiante) && u.TienePermiso("Horarios", "Ver"), CoincidirAccion: true),
                new("Horario de mis estudiantes", "bi-calendar-week", "Horario", "PorMatricula",
                    u => u.IsInRole(RolesSistema.Encargado) && !u.IsInRole(RolesSistema.Estudiante)
                         && u.TienePermiso("Horarios", "Ver"), CoincidirAccion: true),
                new("Registrar notas", "bi-journal-check", "Calificacion", "Index",
                    u => u.IsInRole(RolesSistema.Docente) && u.TienePermiso("Calificaciones", "Crear"), CoincidirAccion: true),
                new("Mis calificaciones", "bi-card-checklist", "Calificacion", "MisCalificaciones",
                    u => u.IsInRole(RolesSistema.Estudiante) && u.TienePermiso("Calificaciones", "Ver"), CoincidirAccion: true),
                new("Calificaciones de mis estudiantes", "bi-card-checklist", "Calificacion", "CalificacionesEstudiantes",
                    u => u.IsInRole(RolesSistema.Encargado) && !u.IsInRole(RolesSistema.Estudiante)
                         && u.TienePermiso("Calificaciones", "Ver"), CoincidirAccion: true),
                new("Pasar asistencia", "bi-check2-square", "Asistencia", "Registrar",
                    u => u.IsInRole(RolesSistema.Docente) && u.TienePermiso("Asistencia", "Crear"), CoincidirAccion: true),
                new("Mi asistencia", "bi-clipboard2-check", "Asistencia", "MiAsistencia",
                    u => u.IsInRole(RolesSistema.Estudiante), CoincidirAccion: true),
                new("Asistencia de mis estudiantes", "bi-clipboard2-check", "Asistencia", "MiAsistencia",
                    u => u.IsInRole(RolesSistema.Encargado) && !u.IsInRole(RolesSistema.Estudiante), CoincidirAccion: true),
                new("Mi beca", "bi-cash-coin", "Beca", "MiBeca",
                    u => u.IsInRole(RolesSistema.Estudiante), CoincidirAccion: true),
                new("Becas de mis estudiantes", "bi-cash-coin", "Beca", "MiBeca",
                    u => u.IsInRole(RolesSistema.Encargado) && !u.IsInRole(RolesSistema.Estudiante), CoincidirAccion: true)
            ]),

            new("Gestión académica", [
                new("Estudiantes", "bi-backpack2", "Estudiante", "Index",
                    u => u.TienePermiso("Estudiantes", "Ver")),
                new("Docentes", "bi-person-workspace", "Docente", "Index",
                    u => u.TienePermiso("Docentes", "Ver")),
                new("Matrículas", "bi-clipboard-check", "Matriculas", "Index",
                    u => u.TienePermiso("Matricula", "Ver")),
                new("Grados y secciones", "bi-diagram-3", "Grado", "Index",
                    u => u.TienePermiso("Grados", "Ver")),
                new("Grupos A/B", "bi-people-fill", "Grupos", "Index",
                    u => u.TienePermiso("Grados", "Ver")),
                new("Cursos", "bi-book", "Curso", "Index",
                    u => u.TienePermiso("Cursos", "Ver")),
                new("Horarios", "bi-calendar-week", "Horario", "Index",
                    u => u.TienePermiso("Horarios", "Crear"), CoincidirAccion: true),
                new("Horarios por docente", "bi-person-lines-fill", "Horario", "PorDocente",
                    u => u.TienePermiso("Horarios", "Crear"), CoincidirAccion: true),
                new("Horarios por grupo", "bi-grid-3x3-gap", "Horario", "PorGrupo",
                    u => u.TienePermiso("Horarios", "Crear"), CoincidirAccion: true),
                new("Asistencia", "bi-clipboard-data", "Asistencia", "Consulta",
                    u => u.TienePermiso("Asistencia", "Ver"), CoincidirAccion: true),
                new("Becas", "bi-cash-coin", "Beca", "Index",
                    u => u.TienePermiso("Becas", "Ver"), CoincidirAccion: true),
                new("Requisitos de beca", "bi-list-check", "Beca", "Requisitos",
                    u => u.TienePermiso("Becas", "Editar"), CoincidirAccion: true),
                new("Supervisión de recursos", "bi-card-checklist", "Recurso", "Supervision",
                    u => (u.IsInRole(RolesSistema.Administrador) || u.IsInRole(RolesSistema.Director))
                         && u.TienePermiso("Recursos", "Ver"), CoincidirAccion: true),
                new("Consulta de calificaciones", "bi-card-checklist", "Calificacion", "Consulta",
                    u => (u.IsInRole(RolesSistema.Administrador) || u.IsInRole(RolesSistema.Director))
                         && u.TienePermiso("Calificaciones", "Ver"), CoincidirAccion: true),
                new("Corrección de notas", "bi-unlock", "Calificacion", "Correcciones",
                    u => (u.IsInRole(RolesSistema.Administrador) || u.IsInRole(RolesSistema.Director))
                         && u.TienePermiso("Calificaciones", "Editar"), CoincidirAccion: true)
            ]),

            new("Comedor", [
                new("Mi tiquete", "bi-ticket-perforated", "Boleteria", "Index",
                    _ => true, CoincidirAccion: true),
                new("Validar tiquetes", "bi-qr-code-scan", "Boleteria", "Validar",
                    u => u.TienePermiso("Boleteria", "Editar"), CoincidirAccion: true),
                new("Control de tiquetes", "bi-clipboard-data", "Boleteria", "Consulta",
                    u => u.TienePermiso("Boleteria", "Ver"), CoincidirAccion: true)
            ]),

            new("Inventario", [
                new("Artículos", "bi-box-seam", "Inventario", "Index",
                    u => u.TienePermiso("Inventario", "Ver"), CoincidirAccion: true),
                new("Tipos de inventario", "bi-tags", "Inventario", "Categorias",
                    u => u.TienePermiso("Inventario", "Ver"), CoincidirAccion: true),
                new("Reportes de inventario", "bi-bar-chart-line", "Inventario", "Reportes",
                    u => u.TienePermiso("Inventario", "Ver"), CoincidirAccion: true)
            ]),

            new("Pautas de actuación", [
                new("Expedientes", "bi-folder2-open", "Pauta", "Index",
                    u => u.TienePermiso("Pautas", "Ver"), CoincidirAccion: true),
                new("Nueva pauta", "bi-plus-circle", "Pauta", "Nueva",
                    u => u.TienePermiso("Pautas", "Crear"), CoincidirAccion: true),
                new("Plantillas del MEP", "bi-file-earmark-text", "Pauta", "Plantillas",
                    u => u.TienePermiso("Pautas", "Ver"), CoincidirAccion: true)
            ]),

            new("Administración", [
                new("Usuarios", "bi-person-gear", "Usuario", "Index",
                    u => u.TienePermiso("Usuarios", "Ver")),
                new("Roles", "bi-person-badge", "Rol", "Index",
                    u => u.TienePermiso("Roles", "Ver")),
                new("Permisos", "bi-shield-lock", "Permiso", "Index",
                    u => u.IsInRole(RolesSistema.Administrador)),
                new("Auditoría", "bi-journal-text", "Auditoria", "Index",
                    u => u.IsInRole(RolesSistema.Administrador)),
                new("Configuración", "bi-gear", "Configuracion", "Index",
                    u => u.TienePermiso("Configuracion", "Ver")),
                new("Tipos de notificación", "bi-bell-gear", "Notificacion", "Configuracion",
                    u => u.IsInRole(RolesSistema.Administrador))
            ])
        ];

        public static IEnumerable<MenuGrupo> Para(ClaimsPrincipal usuario) =>
            Grupos
                .Select(g => g with { Items = g.Items.Where(i => i.Visible(usuario)).ToList() })
                .Where(g => g.Items.Count > 0);
    }
}
