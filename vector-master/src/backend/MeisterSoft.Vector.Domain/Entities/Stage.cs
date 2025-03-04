using MeisterSoft.Vector.Domain.Dtos;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Events;
using MeisterSoft.Vector.Domain.Events.Stages;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Extensions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Entities
{
    public class Stage : Entity, IEntityWithPeriod, IWithPeriod
    {
        public const string RootStageName = "Root_stage";

        public Stage()
        {
            Children = new HashSet<Stage>();
            Incomes = new HashSet<StageIncome>();
            Expenses = new HashSet<StageExpense>();
            StageTeamRelations = new HashSet<StageTeamRelation>();
        }

        //todo: выпилить Index из Stage
        [Obsolete]
        public double Index { get; set; }

        public Guid ProjectId { get; set; }
        public Project Project { get; set; }

        public Guid? ParentId { get; set; }
        public Stage Parent { get; set; }

        public ICollection<Stage> Children { get; set; }

        public ICollection<StageIncome> Incomes { get; set; }

        public ICollection<StageExpense> Expenses { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public ICollection<DocumentRelation> DocumentRelations { get; set; }

        public ICollection<StageTeamRelation> StageTeamRelations { get; set; }

        public ICollection<StageTask> StageTasks { get; set; }

        public ICollection<StageMark> StageMarks { get; set; }

        public decimal WorkingGroupCosts { get; set; }

        public decimal TravelExpenses { get; set; }

        public decimal Cost { get; set; }

        public bool IsSpecial { get; set; }

        //todo: убрать в конструктор когда сущность будет создаваться через него
        public void Init()
        {
            StageTasks = new List<StageTask>();
            StageMarks = new List<StageMark>();
        }

        public StageMark AddMark(ICreateStageMarkDto dto, Guid currentUserId)
        {
            this.Included(e => e.StageMarks);
            dto.Mark.Included(m => m.MarkTeamRelations);

            this.Validate().DoesNotContainMark(dto.Mark);

            ICollection<MarkTeamRelation> markTeamRelations = null;

            if (dto.Mark.IsPartMark())
                markTeamRelations = dto.Mark.ParentMark.MarkTeamRelations;
            else
                markTeamRelations = dto.Mark.MarkTeamRelations;

            var teamIds = markTeamRelations
                   .Where(mtr => !mtr.IsDeleted)
                   .Select(mtr => mtr.TeamId)
                   .ToArray();

            StageMark stageMark = new StageMark(this, dto, teamIds, currentUserId);

            StageMarks.Add(stageMark);

            return stageMark;
        }

        public Period GetPeriod()
        {
            return new Period()
            {
                Start = StartDate,
                End = EndDate
            };
        }

        public void ChangeParentStage(Stage newParentStage, Stage oldParentStage)
        {
            DomainAsserts.NotNull(newParentStage);
            DomainAsserts.NotNull(oldParentStage);

            this.Validate().OldParrentStageEqualToCurrent(oldParentStage);
            this.Validate().NewParrentStageBelongToCurrentProject(newParentStage);
            this.Validate().CurrentPeriodInNewParentStagePeriod(newParentStage);

            ParentId = newParentStage.Id;
        }

        //todo: развести на два метода когда будут наследники
        public void SetPeriod(Period newPeriod)
        {
            DomainAsserts.Included(Project);
            DomainAsserts.Included(Parent);
            DomainAsserts.Included(Children); //todo: сейчас НЕ отработает
            DomainAsserts.Included(StageTasks);
            DomainAsserts.Included(StageMarks);

            //todo: переделать на вложенный Include
            DomainAsserts.Included(StageMarks.SelectMany(m => m.StageTasks)
                .All(t => t != null) ? new object() : null);

            if (Parent.IsRootStage())
                this.Validate().NewPeriodInProjectPeriod(newPeriod);
            else // Is sub stage
                this.Validate().NewPeriodInParentStagePeriod(newPeriod);

            this.Validate().NewPeriodWiderThenChildrenLargestPeriod(newPeriod);
            this.Validate().NewPeriodWiderThenTasksLargestPeriod(newPeriod);
            this.Validate().NewPeriodWiderThenStageMarksLargestPeriod(newPeriod);

            StartDate = newPeriod.Start;
            EndDate = newPeriod.End;
        }

        public bool IsRootStage()
        {
            return Name == RootStageName;
        }

        public void AddTask(StageTask task)
        {
            DomainAsserts.NotNull(task);
            DomainAsserts.Included(StageTasks);

            StageTasks.Add(task);
        }

        public void AttachDocuments(IEnumerable<Guid> documentIds)
        {
            this.Included(e => e.DocumentRelations);

            if (IsSpecial)
                throw new BadRequestException("Cannot attach documents to special stage");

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

        public void SetWorkingGroupCosts(decimal workingGroupCosts)
        {
            if (WorkingGroupCosts != workingGroupCosts)
            {
                AddDomainEvent(new WorkingGroupCostsChangedEvent(
                    projectId: ProjectId,
                    stageId: Id,
                    workingGroupCosts: workingGroupCosts));
            }

            WorkingGroupCosts = workingGroupCosts;
        }

        public void SetTravelExpenses(decimal travelExpenses)
        {
            if (TravelExpenses != travelExpenses)
            {
                AddDomainEvent(new TravelExpensesChangedEvent(
                    projectId: ProjectId,
                    stageId: Id,
                    travelExpenses: travelExpenses));
            }

            TravelExpenses = travelExpenses;
        }

        public void SetCost(decimal cost)
        {
            if (TravelExpenses != cost)
            {
                AddDomainEvent(new CostChangedEvent(
                    projectId: ProjectId,
                    stageId: Id,
                    cost: cost));
            }

            Cost = cost;
        }
    }
}
