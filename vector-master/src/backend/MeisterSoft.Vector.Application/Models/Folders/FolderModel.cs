using System;
using System.Reflection;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Models.Folders
{
    [Obfuscation(Exclude = true)]
    public class FolderModel
    {
        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }

        public string Name { get; set; }

        public FolderModel()
        {

        }

        public FolderModel(Folder folder)
        {
            Id = folder.Id;
            Name = folder.Name;
            ParentId = folder.ParentId;
        }
    }
}
