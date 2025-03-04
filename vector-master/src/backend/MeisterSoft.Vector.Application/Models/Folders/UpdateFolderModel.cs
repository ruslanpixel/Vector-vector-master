using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;

namespace MeisterSoft.Vector.Application.Models.Folders
{
    [Obfuscation(Exclude = true)]
    public class UpdateFolderModel
    {
        [Required]
        [StringLength(512)]
        public string Name { get; set; }
    }
}
