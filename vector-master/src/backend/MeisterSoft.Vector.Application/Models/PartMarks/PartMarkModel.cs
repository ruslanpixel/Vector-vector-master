using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.PartMarks
{
    [Obfuscation(Exclude = true)]
    public class PartMarkModel
    {
        public Guid Id { get; set; }

        public Guid FolderId { get; set; }

        public Guid? MarkId { get; set; }

        public int Index { get; set; }

        public PartMarkModel()
        {

        }

        public PartMarkModel(Mark partMark)
        {
            Id = partMark.Id;
            FolderId = partMark.FolderId;
            Index = partMark.Index;
            MarkId = partMark.ParentMarkId;
        }
    }
}
