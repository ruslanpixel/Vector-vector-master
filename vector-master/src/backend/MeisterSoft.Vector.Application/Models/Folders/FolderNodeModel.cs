using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Models.Marks;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.Folders
{
    [Obfuscation(Exclude = true)]
    public class FolderNodeModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public IReadOnlyCollection<FolderNodeModel> Children { get; set; } = new List<FolderNodeModel>();

        public IReadOnlyCollection<MarkNodeModel> Marks { get; set; } = new List<MarkNodeModel>();

        public FolderNodeModel()
        {

        }

        public FolderNodeModel(Folder folder, IReadOnlyCollection<MarkNodeModel> marks)
        {
            Id = folder.Id;
            Name = folder.Name;
            Marks = marks;
        }
    }
}
