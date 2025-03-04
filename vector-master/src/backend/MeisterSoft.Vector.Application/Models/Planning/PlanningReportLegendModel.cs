using System;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using MeisterSoft.Vector.Application.Queries.Planning.Dtos;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    [Obfuscation(Exclude = true)]
    public class PlanningReportLegendModel
    {
        private static readonly MD5 _md5Hasher = MD5.Create();

        public Guid UserTaskId { get; set; }

        public Guid TaskId { get; set; }

        public Guid UserId { get; set; }

        public IdValueModel UserTaskStatus { get; set; }

        public DateRangeModel TaskDateRange { get; set; }

        //todo: rename to ProjectCode
        public IdValueModel Project { get; set; }

        public IdValueModel ProjectName { get; set; }

        public IdValueModel StageMark { get; set; }

        public IdValueModel Stage { get; set; }

        public IdValueModel Task { get; set; }

        public IdValueModel[] Teams { get; set; }

        public PlanningReportLegendModel()
        {

        }

        public PlanningReportLegendModel(TaskUserPairDto userTaskPair, TaskInfoDto taskInfoDto, TeamDto[] teams)
        {
            UserTaskId = userTaskPair.UserTaskId;
            TaskId = userTaskPair.TaskId;
            UserId = userTaskPair.UserId;

            string stringStatus = userTaskPair.UserTaskStatus.ToString();

            byte[] bytes = _md5Hasher.ComputeHash(Encoding.Default.GetBytes(stringStatus));

            UserTaskStatus = new IdValueModel
            {
                Id = new Guid(bytes),
                Value = stringStatus
            };

            if (taskInfoDto != null)
            {
                Task = new IdValueModel(taskInfoDto.TaskId, taskInfoDto.TaskName);

                if (taskInfoDto.StageId.HasValue)
                    Stage = new IdValueModel(taskInfoDto.StageId, taskInfoDto.StageName);

                if (taskInfoDto.StageMarkId.HasValue)
                    StageMark = new IdValueModel(taskInfoDto.StageMarkId, taskInfoDto.StageMarkName);

                Project = new IdValueModel(taskInfoDto.ProjectId, taskInfoDto.ProjectCode);

                ProjectName = new IdValueModel(taskInfoDto.ProjectId, taskInfoDto.ProjectName);

                if (taskInfoDto.StartDate.HasValue && taskInfoDto.EndDate.HasValue)
                    TaskDateRange = new DateRangeModel(taskInfoDto.StartDate.Value, taskInfoDto.EndDate.Value);
            }

            if (teams != null)
            {
                Teams = teams
                    .Where(team => team != null)
                    .Select(team => new IdValueModel(team.TeamId, team.TeamName))
                    .ToArray();
            }
            else
            {
                Teams = new IdValueModel[0];
            }
        }
    }
}
