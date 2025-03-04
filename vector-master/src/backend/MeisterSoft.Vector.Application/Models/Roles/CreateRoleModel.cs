using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models
{
    public class CreateRoleModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public PermissionModel[] Permissions { get; set; }

        [Required]
        public string DefaultPage { get; set; }
    }
}
