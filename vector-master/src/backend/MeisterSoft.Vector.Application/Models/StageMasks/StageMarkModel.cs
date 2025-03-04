using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.StageMasks
{
    [Obfuscation(Exclude = true)]
    public class StageMarkModel
    {
        public Guid Id { get; set; }

        public Guid MarkId { get; set; }

        public string Name { get; set; }

        public DateRangeModel DateRange { get; set; }

        public string Description { get; set; }

        [Required]
        public DocumentInfoModel[] Documents { get; set; }

        [Required]
        public Guid[] TeamIds { get; set; }

        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public DateRangeModel ParentDuration { get; set; }

        public DateRangeModel LargestChildrenDuration { get; set; }

        public string MarkDescription { get; set; }

        public Guid StageId { get; set; }
        public string StageName { get; set; }

        public StageMarkStatus Status { get; set; }

        public decimal Labor { get; set; }

        public StageMarkModel()
        {

        }

        public StageMarkModel(StageMark stageMark)
        {
            Id = stageMark.Id;
            MarkId = stageMark.MarkId;
            Description = stageMark.Description;
            Status = stageMark.Status;
            Labor = stageMark.Labor;
            DateRange = new DateRangeModel
            {
                Start = stageMark.StartDate,
                End = stageMark.EndDate
            };

            Documents = stageMark.StageMarkDocumentRelations
                .Where(smdr => smdr.IsDeleted == false && smdr.Document != null)
                .Select(smdr => smdr.Document)
                .Select(document => new DocumentInfoModel(document))
                .ToArray();

            TeamIds = stageMark.StageMarkTeamRelations
                .Where(smtr => smtr.IsDeleted == false)
                .Select(smtr => smtr.TeamId)
                .ToArray();
        }

        public StageMarkModel(StageMark stageMark, string stageMarkName, Guid projectId, string projectName,
                string markDescription,
                Guid stageId, string stageName, Guid projectManagerId)
        {
            Id = stageMark.Id;
            MarkId = stageMark.MarkId;
            Description = stageMark.Description;
            Status = stageMark.Status;
            Labor = stageMark.Labor;
            DateRange = new DateRangeModel
            {
                Start = stageMark.StartDate,
                End = stageMark.EndDate
            };

            Documents = stageMark.StageMarkDocumentRelations
                .Where(smdr => smdr.IsDeleted == false && smdr.Document != null)
                .Select(smdr => smdr.Document)
                .Select(document => new DocumentInfoModel(document))
                .ToArray();

            TeamIds = stageMark.StageMarkTeamRelations
                .Where(smtr => smtr.IsDeleted == false)
                .Select(smtr => smtr.TeamId)
                .ToArray();

            ProjectId = projectId;
            ProjectName = projectName;
            ProjectManagerId = projectManagerId;
            MarkDescription = markDescription;
            StageId = stageId;
            StageName = stageName;
            Name = stageMarkName;

            ParentDuration = new DateRangeModel
            {
                Start = stageMark.Stage.StartDate,
                End = stageMark.Stage.EndDate
            };

            LargestChildrenDuration = GetLargestChildrenDuration(stageMark);
        }

        private DateRangeModel GetLargestChildrenDuration(StageMark stageMark)
        {
            var tasks = stageMark.StageTasks
                .Where(task => task.IsDeleted == false)
                .ToArray();

            if (tasks.Count() == 0)
                return null;

            DateTime minStartDate = tasks
                .Select(task => task.StartDate)
                .Min();

            DateTime maxEndDate = tasks
                .Select(task => task.EndDate)
                .Max();

            return new DateRangeModel(minStartDate, maxEndDate);
        }
    }
}
