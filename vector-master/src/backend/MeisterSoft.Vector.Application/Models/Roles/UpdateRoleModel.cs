using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Roles
{
    public class UpdateRoleModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public PermissionModel[] Permissions { get; set; }

        [Required]
        public string DefaultPage { get; set; }
    }
}
