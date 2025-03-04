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
    public sealed class StageExpense : Entity
    {
        public Guid StageId { get; private set; }

        public Stage Stage { get; private set; }

        public string Name { get; private set; }

        //todo: Убрать!
        [Column(TypeName = "Money")]
        public decimal Amount { get; private set; }

        public Guid? CounterpartyId { get; private set; }
        public Counterparty Counterparty { get; private set; }

        public ICollection<DocumentRelation> DocumentRelations { get; private set; }

        private StageExpense()
        {

        }

        public StageExpense(Stage stage, Counterparty counterparty, string name, decimal amount)
        {
            StageId = stage.Id;
            Stage = stage;

            CounterpartyId = counterparty.Id;
            Counterparty = counterparty;

            Name = name;
            Amount = amount;

            DocumentRelations = new List<DocumentRelation>();
        }

        public void Update(Counterparty counterparty, string name, decimal amount)
        {
            CounterpartyId = counterparty.Id;
            Counterparty = counterparty;

            Name = name;
            Amount = amount;
        }

        public void Delete()
        {
            IsDeleted = true;

            this.Included(e => e.DocumentRelations);

            var documentIdsToDelete = DocumentRelations
               .Where(dr => !dr.IsDeleted)
               .Select(dr => dr.DocumentId)
               .ToArray();

            DetachDocuments(documentIdsToDelete);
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
