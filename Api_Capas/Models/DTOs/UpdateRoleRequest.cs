using System.ComponentModel.DataAnnotations;

namespace Api_Capas.Models.DTOs
{
    public class UpdateRoleRequest
    {
        [Required(ErrorMessage = "El rol es requerido")]
        public string Rol { get; set; } = string.Empty;
        public string RoleName { get; internal set; }
    }
}
