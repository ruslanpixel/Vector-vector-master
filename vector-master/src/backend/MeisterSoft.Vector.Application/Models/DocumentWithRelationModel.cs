using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class DocumentWithRelationModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public ulong Size { get; set; }
        
        public DocumentRelationType Type { get; set; }
    }
}
