using System;
using System.Collections.Generic;
using System.Linq;
using MeisterSoft.Vector.Domain.Dtos;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Events;
using MeisterSoft.Vector.Domain.Events.Projects;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Extensions;
using MeisterSoft.Vector.Domain.Validators;
using Newtonsoft.Json.Linq;

namespace MeisterSoft.Vector.Domain.Entities
{
    //todo: прорефачить
    public sealed class Project : Entity, IEntityWithPeriod, IWithPeriod
    {
        public string Name { get; private set; }

        public string ShortName { get; private set; }

        [Obsolete]
        public string FullName { get; private set; }

        public string Code { get; private set; }

        [Obsolete]
        public string Description { get; private set; }

        public DateTime StartDate { get; private set; }

        public DateTime EndDate { get; private set; }

        public Guid? ManagerId { get; private set; }

        public ICollection<ProjectUser> AllowedUsers { get; private set; }

        [Obsolete]
        public ProjectStatus Status { get; private set; }

        public ICollection<Stage> Stages { get; private set; }

        public ICollection<DocumentRelation> DocumentRelations { get; set; }

        public string Currency { get; private set; }

        [Obsolete]
        public IndirectCostsRatio IndirectCostsRatio { get; set; }

        [Obsolete]
        public ICollection<DirectExpense> DirectExpenses { get; private set; }

        public Guid? CustomerId { get; private set; }

        public Counterparty Customer { get; private set; }

        [Obsolete]
        public ICollection<ProjectSubcontractorRelation> Subcontractors { get; private set; }

        [Obsolete]
        public string CustomerSupervisor { get; private set; }

        [Obsolete]
        public string ChiefProjectEngineerFromCustomer { get; private set; }

        public string ContractNumber { get; private set; }

        public DateTime ContractDate { get; private set; }

        public string StageIndexesTree { get; private set; }

        public Guid? CustomerManagerContactId { get; private set; }
        public Contact CustomerManagerContact { get; private set; }

        public ICollection<ProjectContactRelation> CustomerContacts { get; private set; }

        public bool HasImage { get; private set; }

        public ICollection<ProjectDocumentSoftRelation> ProjectDocumentSoftRelations { get; private set; }

        public Project()
        {
            Stages = new HashSet<Stage>();
            DocumentRelations = new HashSet<DocumentRelation>();
            IndirectCostsRatio = new IndirectCostsRatio();
            DirectExpenses = new HashSet<DirectExpense>();
        }

        public Project(
            string name,
            string shortName,
            string code,
            string currency,
            string contractNumber,
            DateTime contractDate,
            Period period,
            Guid projectManagerId,
            IEnumerable<Guid> allowedUserIds,
            Counterparty customer,
            Contact customerManagerContact,
            decimal projectIncome)
        {
            Name = name;
            ShortName = shortName;
            Code = code;
            Currency = currency;
            ContractNumber = contractNumber;
            ContractDate = contractDate;

            StartDate = period.Start;
            EndDate = period.End;

            this.Validate().ProjectManagerContainsInAllowedUsers(projectManagerId, allowedUserIds);

            ManagerId = projectManagerId;
            AllowedUsers = new List<ProjectUser>();
            SetAllowedUsers(allowedUserIds);

            SetCustomer(customer);

            SetCustomerManagerContact(customerManagerContact);

            Stages = new List<Stage>();

            Stage stage = new Stage
            {
                ProjectId = Id,
                Parent = null,
                Name = Stage.RootStageName,
                StartDate = StartDate,
                EndDate = EndDate
            };

            StageIncome stageIncome = new StageIncome(
                stage: stage,
                name: null,
                amount: projectIncome,
                number: null,
                date: default(DateTime),
                prepayment: 0);

            stage.Incomes.Add(stageIncome);
            Stages.Add(stage);

            IndirectCostsRatio = new IndirectCostsRatio();

            ProjectDocumentSoftRelations = new List<ProjectDocumentSoftRelation>();
        }

        public void SetHasImage()
        {
            HasImage = true;
        }

        public void UnsetHasImage()
        {
            HasImage = false;
        }

        public Period GetPeriod()
        {
            return new Period()
            {
                Start = StartDate,
                End = EndDate
            };
        }

        public void ChangeStagesTreeAndParents(JToken tree, IEnumerable<ParentMove> parentMoves)
        {
            DomainAsserts.NotNull(tree);
            DomainAsserts.NotNull(parentMoves);

            SetStageIndexesTree(tree);

            Guid rootStageId = GetRootStageId();

            foreach (var parentMove in parentMoves)
                ChangeStageParent(parentMove);
        }

        private void ChangeStageParent(ParentMove parentMove)
        {
            Guid rootStageId = GetRootStageId();

            Guid newParentStageId = default;
            Guid oldParentStageId = default;

            switch (parentMove)
            {
                case FromToParentMove fromToParentMove:
                    {
                        newParentStageId = fromToParentMove.NewParentStageId;
                        oldParentStageId = fromToParentMove.OldParentStageId;
                        break;
                    }

                case FromRootParentMove fromRootParentMove:
                    {
                        newParentStageId = fromRootParentMove.NewParentStageId;
                        oldParentStageId = rootStageId;
                        break;
                    }

                case ToRootParentMove toRootParentMove:
                    {
                        newParentStageId = rootStageId;
                        oldParentStageId = toRootParentMove.OldParentStageId;
                        break;
                    }
            }

            var stage = GetStageWithCheckExists(parentMove.StageId);
            var newParentStage = GetStageWithCheckExists(newParentStageId);
            var oldParentStage = GetStageWithCheckExists(oldParentStageId);

            if (newParentStage.IsSpecial && stage.IsSpecial == false)
                throw new BadRequestException("Cannot set new parent stage: parent stage is spercial and this not");

            if (newParentStage.IsRootStage() && stage.IsSpecial)
                throw new BadRequestException("Cannot set new parent stage: new parent stage is root");

            stage.ChangeParentStage(newParentStage, oldParentStage);
        }

        public void Update(
            string name,
            string shortName,
            string code,
            string currency,
            string contractNumber,
            DateTime contractDate,
            Period period,
            Guid projectManagerId,
            IEnumerable<Guid> allowedUserIds,
            Counterparty customer,
            Contact customerManagerContact,
            decimal projectIncome)
        {
            Name = name;
            ShortName = shortName;
            Code = code;
            Currency = currency;
            ContractNumber = contractNumber;
            ContractDate = contractDate;

            SetPeriod(period);

            this.Validate().ProjectManagerContainsInAllowedUsers(projectManagerId, allowedUserIds);

            ManagerId = projectManagerId;
            SetAllowedUsers(allowedUserIds);

            SetCustomer(customer);

            SetCustomerManagerContact(customerManagerContact);

            UpdateIncome(projectIncome);
        }

        //todo: вынести income в поле проекта
        private void UpdateIncome(decimal projectIncome)
        {
            this.Included(e => e.Stages);
            //todo; проверять так же что Incomes included

            Stage rootStage = Stages.FirstOrDefault(stage => stage.IsRootStage());

            if (rootStage == null)
                throw new Exception("Root stage not found during project update.");

            StageIncome rootIncome = rootStage.Incomes.FirstOrDefault();

            if (rootStage == null)
                throw new Exception("Root Income not found during project update.");

            if (rootIncome.Amount != projectIncome)
            {
                rootIncome.UpdateAmount(projectIncome);

                AddDomainEvent(new TotalCostOfContractWithoutVacChangedEvent(Id, projectIncome));
            }
        }

        private Guid GetRootStageId()
        {
            DomainAsserts.Included(Stages); //todo: сейчас не рабоатет!

            return Stages.First(st => st.IsRootStage()).Id;
        }

        private Stage GetStageWithCheckExists(Guid stageId)
        {
            DomainAsserts.Included(Stages); //todo: сейчас не рабоатет!

            var stage = Stages.FirstOrDefault(st => st.Id == stageId);

            if (stage == null)
                throw new EntityNotFoundException<Stage>(stageId);

            return stage;
        }

        private void SetStageIndexesTree(JToken tree)
        {
            DomainAsserts.NotNull(tree);

            if (tree.Type != JTokenType.Null)
                StageIndexesTree = tree.ToString();
            else
                StageIndexesTree = null;
        }

        public void SetPeriod(Period newPeriod)
        {
            DomainAsserts.Included(Stages);

            this.Validate().NewProjectPeriodWiderThenStagesLargestPeriod(newPeriod);

            StartDate = newPeriod.Start;
            EndDate = newPeriod.End;
        }

        public void SetCustomer(Counterparty customer)
        {
            DomainAsserts.NotNull(customer);

            CustomerId = customer.Id;
        }

        public void SetCustomerManagerContact(Contact customerManagerContact)
        {
            if (customerManagerContact == null)
                return;

            CustomerManagerContactId = customerManagerContact.Id;
        }

        public void SetAllowedUsers(IEnumerable<Guid> allowedUserIds)
        {
            var addedAllowedUserIds = this.UpdateRelations(
                relationsCollectionSelector: e => e.AllowedUsers,
                secondEntityIdSelector: r => r.UserId,
                relationFactory: userId => new ProjectUser(this, userId),
                secondEntityIds: allowedUserIds);

            foreach (var addedAllowedUserId in addedAllowedUserIds)
                AddDomainEvent(new ProjectManagerSetEvent(projectId: Id, projectManagerId: addedAllowedUserId));
        }

        //---CustomerContacts------------------------------------------------------------------------------------------

        //todo: объединить методы
        public void SetCustomerContacts(Guid[] postedContactIds)
        {
            DomainAsserts.NotNull(postedContactIds);

            if (CustomerContacts == null)
                CustomerContacts = new List<ProjectContactRelation>();

            foreach (Guid contactId in postedContactIds)
                CustomerContacts.Add(new ProjectContactRelation(Id, contactId));
        }

        public void UpdateCustomerContacts(List<Guid> contactIds)
        {
            DomainAsserts.NotNull(contactIds);

            this.Included(e => e.CustomerContacts);

            this.UpdateRelations(
               relationsCollectionSelector: e => e.CustomerContacts,
               secondEntityIdSelector: r => r.ContactId,
               relationFactory: contactId => new ProjectContactRelation(Id, contactId),
               secondEntityIds: contactIds);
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

        public void AttachSoftDocuments(IEnumerable<Guid> documentIds)
        {
            this.Included(e => e.ProjectDocumentSoftRelations);

            this.CreateRelations(
                relationsCollectionSelector: e => e.ProjectDocumentSoftRelations,
                secondEntityIdSelector: r => r.DocumentId,
                relationFactory: documentId => new ProjectDocumentSoftRelation(this, documentId),
                secondEntityIds: documentIds);
        }
    }
}
