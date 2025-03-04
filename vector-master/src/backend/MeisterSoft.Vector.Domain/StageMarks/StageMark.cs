using MeisterSoft.Vector.Domain.Dtos;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Events.StageMarks;
using MeisterSoft.Vector.Domain.Extensions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMark : Entity, IEntityWithPeriod, IWithPeriod
    {
        public Guid MarkId { get; private set; }

        public Mark Mark { get; private set; }

        public Guid StageId { get; private set; }
        public Stage Stage { get; private set; }

        public ICollection<StageMarkTeamRelation> StageMarkTeamRelations { get; private set; }

        public ICollection<StageTask> StageTasks { get; private set; }

        public DateTime StartDate { get; private set; }

        public DateTime EndDate { get; private set; }

        public string Description { get; private set; }

        public ICollection<StageMarkDocumentRelation> StageMarkDocumentRelations { get; private set; }

        public StageMarkStatus Status { get; private set; }

        public decimal Labor { get; private set; }

        public ICollection<StageMarkParameterValue> ParameterValues { get; private set; }

        /// <summary>
        /// For EF
        /// </summary>
        private StageMark()
        {

        }

        public StageMark(Stage stage, ICreateStageMarkDto dto, Guid[] teamIds, Guid currentUserId)
        {
            Stage = stage;
            StageId = stage.Id;

            Mark = dto.Mark;
            MarkId = dto.Mark.Id;

            InitTask();

            SetLabor(dto.Labor);
            SetDescription(dto.Description);

            SetPeriod(dto.Period);
            InitTeams(teamIds);
            InitDocuments(dto.DocumentIds);
            InitParameterValues(dto.ParameterValues);

            AddDomainEvent(new StageMarkCreatedEvent(
                whoCreatedMarkUserId: currentUserId,
                stageMarkId: Id,
                date: DateTimeOffset.UtcNow));
        }

        public void SetLabor(decimal labor)
        {
            Labor = labor;
        }

        public void Delete()
        {
            this.Included(e => e.StageMarkTeamRelations);
            this.Included(e => e.StageTasks);
            this.Included(e => e.ParameterValues);

            this.Validate().NotHasTasks();

            IsDeleted = true;

            var nonDeletedTeamsRelations = StageMarkTeamRelations
                .Where(t => !t.IsDeleted)
                .ToArray();

            foreach (var teamRelation in nonDeletedTeamsRelations)
                teamRelation.Delete();

            foreach (var parameterValue in ParameterValues)
                parameterValue.Delete();
        }

        public void UpdateTeams(IEnumerable<Guid> teamIds)
        {
            this.Included(e => e.StageMarkTeamRelations);

            this.UpdateRelations(
                relationsCollectionSelector: e => e.StageMarkTeamRelations,
                secondEntityIdSelector: r => r.TeamId,
                relationFactory: teamId => new StageMarkTeamRelation(Id, teamId),
                secondEntityIds: teamIds);
        }

        public void UpdateDocuments(IEnumerable<Guid> documentIds)
        {
            this.Included(e => e.StageMarkDocumentRelations);

            this.UpdateRelations(
                relationsCollectionSelector: e => e.StageMarkDocumentRelations,
                secondEntityIdSelector: r => r.DocumentId,
                relationFactory: teamId => new StageMarkDocumentRelation(Id, teamId),
                secondEntityIds: documentIds);
        }

        public void SetPeriod(Period newPeriod)
        {
            this.Included(e => e.StageTasks);

            this.Validate().NewPeriodInStagePeriod(newPeriod);
            this.Validate().NewPeriodWiderThenAggregateMarkTasksPeriod(newPeriod);

            StartDate = newPeriod.Start;
            EndDate = newPeriod.End;
        }

        public void SetDescription(string desciption)
        {
            Description = desciption;
        }

        public Period GetPeriod()
        {
            return new Period()
            {
                Start = StartDate,
                End = EndDate
            };
        }

        public void AddTask(StageTask task)
        {
            DomainAsserts.NotNull(task);
            DomainAsserts.Included(StageTasks);

            this.Validate().IsUniqueName(task.Name);

            StageTasks.Add(task);
        }

        public void SetStatus(StageMarkStatus newStageMarkStatus)
        {
            Status = newStageMarkStatus;
        }

        internal void SetValues((Guid markParameterId, int? value)[] markParameterValueTuples)
        {
            this.Included(e => e.ParameterValues);

            var markParameterIds = markParameterValueTuples
                .Select(tuple => tuple.markParameterId)
                .ToArray();

            this.UpdateRelations(
                relationsCollectionSelector: e => e.ParameterValues,
                secondEntityIdSelector: r => r.MarkParameterId,
                relationFactory: markParameterId => new StageMarkParameterValue(this, markParameterId),
                secondEntityIds: markParameterIds);

            var actualParameterValues = ParameterValues.Where(parameterValue => !parameterValue.IsDeleted).ToArray();
            foreach (var parameterValue in actualParameterValues)
            {
                var value = markParameterValueTuples
                    .First(tuple => tuple.markParameterId == parameterValue.MarkParameterId).value;
                parameterValue.UpdateValue(value);
            }
        }

        internal void ResetParameter(Guid markParameterId)
        {
            var parameterValue = GetParameterValueByMarkParameterId(markParameterId);

            parameterValue?.ResetValue();
        }

        private StageMarkParameterValue GetParameterValueByMarkParameterId(Guid markParameterId)
        {
            this.Included(e => e.ParameterValues);

            return ParameterValues
                .FirstOrDefault(_parameterValue => _parameterValue.MarkParameterId == markParameterId);
        }

        private void InitTask()
        {
            StageTasks = new List<StageTask>();
        }

        private void InitParameterValues((Guid markParameterId, int? value)[] parameterValues)
        {
            ParameterValues = new List<StageMarkParameterValue>();

            foreach (var (markParameterId, value) in parameterValues)
            {
                var parameterValue = new StageMarkParameterValue(this, markParameterId);
                parameterValue.UpdateValue(value);
                ParameterValues.Add(parameterValue);
            }
        }

        private void InitTeams(IEnumerable<Guid> teamIds)
        {
            StageMarkTeamRelations = new List<StageMarkTeamRelation>();

            foreach (var teamId in teamIds)
            {
                var stageMarkTeamRelation = new StageMarkTeamRelation(Id, teamId);
                StageMarkTeamRelations.Add(stageMarkTeamRelation);
            }
        }

        private void InitDocuments(Guid[] documentIds)
        {
            StageMarkDocumentRelations = new List<StageMarkDocumentRelation>();

            foreach (var documentId in documentIds)
            {
                var stageMarkDocumentRelation = new StageMarkDocumentRelation(Id, documentId);
                StageMarkDocumentRelations.Add(stageMarkDocumentRelation);
            }
        }
    }
}
