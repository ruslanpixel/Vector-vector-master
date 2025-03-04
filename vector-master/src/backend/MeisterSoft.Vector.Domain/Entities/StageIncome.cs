using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Events;
using MeisterSoft.Vector.Domain.Extensions;
using MeisterSoft.Vector.Domain.Validators;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class StageIncome : Entity
    {
        public string Name { get; private set; }

        //todo: Убрать!
        [Column(TypeName = "Money")]
        public decimal Amount { get; private set; }

        public string Number { get; private set; }

        public DateTime Date { get; private set; }

        public decimal Prepayment { get; private set; }

        public Guid StageId { get; private set; }
        public Stage Stage { get; private set; }

        public ICollection<DocumentRelation> DocumentRelations { get; private set; }

        private StageIncome()
        {

        }

        public StageIncome(Stage stage, string name, decimal amount, string number, DateTime date, decimal prepayment)
        {
            Stage = stage;
            StageId = stage.Id;

            Name = name;
            Amount = amount;
            Number = number;
            Date = date;
            Prepayment = prepayment;

            DocumentRelations = new List<DocumentRelation>();
        }

        public void Update(string name, decimal amount, string number, DateTime date, decimal prepayment)
        {
            Name = name;
            Amount = amount;
            Number = number;
            Date = date;
            Prepayment = prepayment;
        }

        public void Delete()
        {
            IsDeleted = true;

            var documentIdsToDelete = DocumentRelations
             .Where(dr => !dr.IsDeleted)
             .Select(dr => dr.DocumentId)
             .ToArray();

            DetachDocuments(documentIdsToDelete);
        }

        public void UpdateAmount(decimal amount)
        {
            Amount = amount;
        }

        public void AttachDocuments(IEnumerable<Guid> documentIds)
        {
            this.Included(e => e.DocumentRelations);

            this.CreateRelations(
                relationsCollectionSelector: e => e.DocumentRelations,
                secondEntityIdSelector: r => r.DocumentId,
                relationFactory: documentId => new DocumentRelation(this, documentId),
                secondEntityIds: documentIds);
        }

        public void DetachDocuments(IEnumerable<Guid> documentIds)
        {
            this.Included(e => e.DocumentRelations);

            var deletedDocumentRelations = this.DeleteRelations(
                relationsCollectionSelector: e => e.DocumentRelations,
                secondEntityIdSelector: r => r.DocumentId,
                secondEntityIds: documentIds);

            var documentIdsToWhichReletionsDeleted = deletedDocumentRelations
                .Select(dr => dr.DocumentId)
                .ToArray();

            if (documentIdsToWhichReletionsDeleted.Any())
                AddDomainEvent(new RelationsToDocumentsDeletedEvent(documentIdsToWhichReletionsDeleted));
        }
    }
}
