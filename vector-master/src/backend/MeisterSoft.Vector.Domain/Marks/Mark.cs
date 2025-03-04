using MeisterSoft.Vector.Domain.Dtos;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Events.MarkParameters;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Extensions;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using MeisterSoft.Vector.Domain.Validators;

namespace MeisterSoft.Vector.Domain.Marks
{
    public sealed class Mark : Entity, IMark, IPartMark
    {
        // начинается с 0 индексы Parts
        private const int startPartIndex = 0;

        public const int MaxParts = 10;

        /// <summary>
        /// Обозначение
        /// </summary>
        public string Title { get; private set; }

        /// <summary>
        /// Наименование
        /// </summary>
        public string Description { get; private set; }

        public CheckList CheckList { get; private set; }

        public Guid[] TemplateTasksOrder { get; private set; }

        public Guid FolderId { get; private set; }
        public Folder Folder { get; private set; }

        public ICollection<StageMark> StageMarks { get; private set; }

        public ICollection<TemplateTask> TemplateTasks { get; private set; }

        public ICollection<MarkTeamRelation> MarkTeamRelations { get; private set; }

        public ICollection<Mark> PartMarks { get; private set; }

        public Guid? ParentMarkId { get; private set; }
        public Mark ParentMark { get; private set; }

        public int Index { get; private set; }

        public ICollection<MarkParameter> MarkParameters { get; private set; }

        public bool IsFormulaEnabled { get; private set; }

        public string Formula { get; private set; }

        /// <summary>
        /// For EF
        /// </summary>
        private Mark()
        {

        }

        /// <summary>
        /// As Mark
        /// </summary>
        public Mark(Folder folder, string title, string description, Guid[] teamIds)
        {
            Folder = folder;
            FolderId = folder.Id;

            Title = title;
            Description = description;

            StageMarks = new List<StageMark>();
            TemplateTasks = new List<TemplateTask>();
            MarkTeamRelations = new List<MarkTeamRelation>();
            PartMarks = new List<Mark>();

            foreach (var teamId in teamIds)
                MarkTeamRelations.Add(new MarkTeamRelation(Id, teamId));
        }

        /// <summary>
        /// As PartMark
        /// </summary>
        public Mark(
            Folder folder,
            Mark mark,
            int index,
            CheckList checkList,
            ICollection<TemplateTask> parentTemplateTasks,
            Guid[] parentTemplateTasksOrder)
        {
            Folder = folder;
            FolderId = folder.Id;

            ParentMark = mark;
            ParentMarkId = mark.Id;

            Index = index;

            CheckList = checkList;

            // Копируем TemlateTasks с сохранением сопоставления новых со старыми айдшниками
            Dictionary<Guid, Guid> copiedIdByParentIdDictionary = new Dictionary<Guid, Guid>();
            TemplateTasks = new List<TemplateTask>();
            foreach (var parentTemplateTask in parentTemplateTasks)
            {
                var copiedTemplateTask = new TemplateTask(
                    markId: Id,
                    mark: this, //
                    name: parentTemplateTask.Name,
                    completionPercentage: parentTemplateTask.CompletionPercentage,
                    manHours: parentTemplateTask.ManHours);

                TemplateTasks.Add(copiedTemplateTask);

                Guid parentTemplateTaskId = parentTemplateTask.Id;
                Guid copiedTemplateTaskId = copiedTemplateTask.Id;
                copiedIdByParentIdDictionary.Add(parentTemplateTaskId, copiedTemplateTaskId);
            }

            // Создаём новый оредер на основе сопоставления
            var templateTasksOrderList = new List<Guid>();
            foreach (Guid parentTemplateTasksId in parentTemplateTasksOrder)
            {
                if (copiedIdByParentIdDictionary.TryGetValue(parentTemplateTasksId, out Guid newTemplateTaskId))
                    templateTasksOrderList.Add(newTemplateTaskId);
            }
            TemplateTasksOrder = templateTasksOrderList.ToArray();

            StageMarks = new List<StageMark>();
        }

        public string GetPartMarkTitle()
        {
            return PartMarkTitleBuilder.Build(ParentMark.Title, Index);
        }

        void IMark.Update(string title, string description, Guid[] teamIds)
        {
            this.Validate().IsNotPartMark();

            Title = title;
            Description = description;

            UpdateTeams(teamIds);
        }

        void IMark.Delete()
        {
            this.Included(e => e.MarkTeamRelations);
            this.Included(e => e.PartMarks);
            this.Included(e => e.TemplateTasks);
            this.Included(e => e.StageMarks);
            this.Included(e => e.MarkParameters);

            //todo: добавить тест на эти условия
            this.Validate().IsNotPartMark();
            this.Validate().NotHasPartMarks();
            this.Validate().NotHasTasks();
            this.Validate().NotHasStageMarks();

            IsDeleted = true;

            // Удалить все связи с командами
            var nonDeletedTeamRelations = MarkTeamRelations.Where(r => !r.IsDeleted);
            foreach (var teamRelation in nonDeletedTeamRelations)
                teamRelation.Delete();

            foreach (var markParameter in MarkParameters)
                markParameter.Delete();
        }

        void IPartMark.Delete()
        {
            this.Included(e => e.TemplateTasks);
            this.Included(e => e.StageMarks);

            //todo: добавить тест на эти условия
            this.Validate().NotHasTasks();
            this.Validate().NotHasStageMarks();

            IsDeleted = true;
        }

        public CheckList GetCheckListOrDefault()
        {
            if (CheckList == null)
                return CheckList.GetDefault();

            return CheckList;
        }

        public Guid[] GetTemplateTasksOrderOrDefault()
        {
            if (TemplateTasksOrder == null)
                return new Guid[0];

            return TemplateTasksOrder;
        }

        private void UpdateTeams(Guid[] teamIds)
        {
            DomainAsserts.NotNull(teamIds);

            this.Included(e => e.MarkTeamRelations);

            this.Validate().IsNotPartMark();

            this.UpdateRelations(
                relationsCollectionSelector: e => e.MarkTeamRelations,
                secondEntityIdSelector: r => r.TeamId,
                relationFactory: teamId => new MarkTeamRelation(Id, teamId),
                secondEntityIds: teamIds);
        }

        Mark IMark.AddPartMarkToEnd()
        {
            this.Included(e => e.PartMarks);
            this.Included(e => e.Folder);
            this.Included(e => e.TemplateTasks);

            this.Validate().IsNotPartMark();
            this.Validate().NumberOfPartsNotEqualToMaxParts();

            int newIndex = GetNextPartIndex();

            var templateTasks = TemplateTasks
                .Where(templateTask => !templateTask.IsDeleted)
                .ToArray();

            var partMark = new Mark(
                folder: Folder,
                mark: this,
                index: newIndex,
                checkList: CheckList,
                parentTemplateTasks: templateTasks,
                parentTemplateTasksOrder: GetTemplateTasksOrderOrDefault());

            PartMarks.Add(partMark);

            return partMark;
        }

        void IMark.DeleteLastPartMark()
        {
            this.Included(e => e.PartMarks);

            this.Validate().IsNotPartMark();

            var lastPartMark = GetLastPartMark();

            if (lastPartMark == null)
                return;

            ((IPartMark)lastPartMark).Delete();
        }

        private Mark GetLastPartMark()
        {
            var noDeletedPartMarksOrderedByIndex = PartMarks
               .Where(pm => !pm.IsDeleted)
               .OrderBy(pm => pm.Index)
               .ToArray();

            return noDeletedPartMarksOrderedByIndex.LastOrDefault();
        }

        public bool IsPartMark()
        {
            return ParentMarkId != null;
        }

        public void SetCheckList(CheckList checkList)
        {
            CheckList = checkList;
        }

        public void SetTemplateTasksOrder(IEnumerable<Guid> templateTaskIds)
        {
            TemplateTasksOrder = templateTaskIds.ToArray();
        }

        public void AddTemplateTask(TemplateTask templateTask)
        {
            DomainAsserts.NotNull(templateTask);

            this.Included(e => e.TemplateTasks);

            TemplateTasks.Add(templateTask);
        }

        public void CreateTemplateTasksWithDeleledOldsAndReordering(
            IReadOnlyCollection<TemplateTask> templateTasksToCreate)
        {
            DeleteAllTemplateTasks();

            var order = new List<Guid>();
            foreach (var templateTask in templateTasksToCreate)
                order.Add(templateTask.Id);

            SetTemplateTasksOrder(order);

            AddTemplateTasks(templateTasksToCreate);
        }

        MarkParameter IMark.AddParameter(IMarkParameterDto markParameterDto,
            IEnumerable<KeyValuePair<string, int>> availableValues)
        {
            this.Included(e => e.MarkParameters);

            this.Validate().IsNotPartMark();
            this.Validate().MarkParameterNameIsUnique(markParameterDto.Name);
            this.Validate().MarkParameterVariableNameIsUnique(markParameterDto.VariableName);

            var markParameter = new MarkParameter(this, markParameterDto,
                availableValues);

            MarkParameters.Add(markParameter);

            return markParameter;
        }

        void IMark.UpdateParameter(Guid markParameterId, IMarkParameterDto markParameterDto,
            IEnumerable<KeyValuePair<string, int>> availableValues, bool resetValues)
        {
            this.Included(e => e.MarkParameters);

            this.Validate().IsNotPartMark();
            this.Validate().MarkParameterNameIsUnique(markParameterId, markParameterDto.Name);
            this.Validate().MarkParameterVariableNameIsUnique(markParameterId, markParameterDto.VariableName);

            var markParameter = GetMarkParameterOrThrowException(markParameterId);

            markParameter.ChangeName(markParameterDto.Name);
            markParameter.ChangeDescription(markParameterDto.Description);
            markParameter.ChangeUnit(markParameterDto.Unit);
            markParameter.ChangeVariableName(markParameterDto.VariableName);
            var typeChanged = markParameter.ChangeType(markParameterDto.Type, availableValues);

            if (resetValues || typeChanged)
                AddDomainEvent(new MarkParameterChangedEvent(Id, markParameter.Id));
        }

        void IMark.DeleteParameter(Guid markParameterId)
        {
            this.Included(e => e.MarkParameters);

            this.Validate().IsNotPartMark();

            var markParameter = GetMarkParameterOrThrowException(markParameterId);

            markParameter.Delete();
        }

        void IMark.SetEnabledToParameter(Guid markParameterId, bool isEnabled)
        {
            this.Included(e => e.MarkParameters);

            this.Validate().IsNotPartMark();

            var markParameter = GetMarkParameterOrThrowException(markParameterId);

            markParameter.ChangeIsEnabled(isEnabled);
        }

        void IMark.SetIsEnabledToFormula(bool isEnabled)
        {
            this.Validate().IsNotPartMark();

            IsFormulaEnabled = isEnabled;
        }

        void IMark.SetFormula(string formula)
        {
            this.Validate().IsNotPartMark();
            this.Validate().IsValidFormula(formula);

            Formula = formula;
        }

        private void AddTemplateTasks(IEnumerable<TemplateTask> templateTasksToCreate)
        {
            DomainAsserts.NotNull(templateTasksToCreate);

            this.Included(e => TemplateTasks);

            foreach (var templateTask in templateTasksToCreate)
                TemplateTasks.Add(templateTask);
        }

        private void DeleteAllTemplateTasks()
        {
            this.Included(e => TemplateTasks);

            foreach (var templateTask in TemplateTasks)
                templateTask.Delete();
        }

        private int GetNextPartIndex()
        {
            var noDeletedPartMarksCount = PartMarks
             .Where(pm => !pm.IsDeleted)
             .Count();

            return noDeletedPartMarksCount + startPartIndex;
        }

        private MarkParameter GetMarkParameterOrThrowException(Guid markParameterId)
        {
            var markParameter = MarkParameters
               .FirstOrDefault(_markParameter => _markParameter.Id == markParameterId);

            if (markParameter == null)
                throw new EntityNotFoundException<MarkParameter>(markParameterId);

            return markParameter;
        }
    }
}
