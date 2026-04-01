using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_Capas.Models
{
    public class Producto
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="El codigo es requerido")]
        public string codigo { get; set; }=string.Empty;
        [Required(ErrorMessage = "La descripcion es requerido")]
        public string? descripcion { get; set; }
        [Required(ErrorMessage = "El precio es requerido")]
        [Range(1,100)]
        public int precio { get; set; }
        public int Stock {  get; set; }
        public int IdCategoria { get; set; }
        [ForeignKey("IdCategoria")]
        public Categoria? categoria { get; set; }
    }
}
