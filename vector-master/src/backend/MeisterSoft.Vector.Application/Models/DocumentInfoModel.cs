using System;
using System.Reflection;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Models
{
    //todo: добавить ContentType
    [Obfuscation(Exclude = true)]
    public class DocumentInfoModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public ulong Size { get; set; }

        public DocumentInfoModel()
        {

        }

        public DocumentInfoModel(Document document)
        {
            Id = document.Id;
            Name = document.Name;
            Size = document.Size;
        }
    }
}
