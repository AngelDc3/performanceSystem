namespace performanceSystem.Models
{
    public class Tarea
    {
        // mapea a ID_Tarea (PK)
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        // Prioridad como texto: 'Alta', 'Media', 'Baja'
        public string Prioridad { get; set; } = "Media";
        // FK columns
        public int ProyectoId { get; set; }
        public int UsuarioAsignadoId { get; set; }
        public int CategoriaId { get; set; }
        public int EstadoId { get; set; }
    }
}
