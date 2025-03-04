using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Folders
{
    public class CreateFolderModel
    {
        [Required]
        [StringLength(512)]
        public string Name { get; set; }
    }
}
