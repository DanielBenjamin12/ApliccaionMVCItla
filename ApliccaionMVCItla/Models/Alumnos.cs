using System.ComponentModel.DataAnnotations;

namespace ApliccaionMVCItla.Models
{
    public class Alumnos
    {

        [Key]
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public DateTime Fecha_Nacicmiento { get; set; }
        public genero Genero { get; set; }
        public Carreras? Carreras { get; set; }
        public int CarrerasId { get; set; }

        public int Edad
        {
            get
            {
                if (Fecha_Nacicmiento == null) return 0;

                var today = DateTime.Now.Year;
                var edad = today - Fecha_Nacicmiento.Year;
                return edad;
            }
        }

        public enum genero
        {
            Masculino,
            Femenino
        }
    }
}
