using System.ComponentModel.DataAnnotations;

namespace ApliccaionMVCItla.Models
{
    public class Carreras
    {
        [Key]
        public int Id { get; set; }
        public string? Nombre { get; set; }

        public ICollection<Alumnos>? Alumnos { get; set; }
    }
}
