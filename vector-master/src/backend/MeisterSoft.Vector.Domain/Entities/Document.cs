using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.StageMarks;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class Document : Entity
    {
        public string Name { get; private set; }

        public ulong Size { get; private set; }

        public byte[] Content { get; private set; }

        public string ContentType { get; private set; }

        public ICollection<DocumentRelation> DocumentRelations { get; private set; }

        public ICollection<ProjectDocumentSoftRelation> ProjectDocumentSoftRelations { get; private set; }

        public ICollection<StageMarkDocumentRelation> StageMarkDocumentRelations { get; private set; }

        private Document()
        {

        }

        public Document(string name, ulong size, string contentType)
        {
            Name = name;
            Size = size;
            ContentType = contentType;

            DocumentRelations = new List<DocumentRelation>();
            ProjectDocumentSoftRelations = new List<ProjectDocumentSoftRelation>();
        }

        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
