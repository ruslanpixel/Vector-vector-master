using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Queries.Planning.Dtos;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Services
{
    public class PlanningReportLegendCalculator
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public PlanningReportLegendCalculator(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<PlanningReportLegendModel[]> CalculateAsync()
        {
            var allTasks = await _getQueryableQuery.Execute<StageTask>()
                .Where(task => task.StageMarkId != null)
                .Select(task => new TaskInfoDto
                {
                    TaskId = task.Id,
                    StartDate = task.StartDate,
                    EndDate = task.EndDate,
                    TaskName = task.Name,
                    StageMarkId = task.StageMark.Id,
                    StageMarkName = task.StageMark.Mark.Title //todo: partMarkName
                        ?? task.StageMark.Mark.ParentMark.Title + " " + (task.StageMark.Mark.Index + 1),
                    StageId = task.StageMark.Stage.Id,
                    StageName = task.StageMark.Stage.Name,
                    ProjectId = task.StageMark.Stage.Project.Id,
                    ProjectCode = task.StageMark.Stage.Project.Code,
                    ProjectName = task.StageMark.Stage.Project.Name
                })
                .ToArrayAsync();

            //todo: подумать как можно уменьшить кол-во запросов к базе
            var userTeams = await _getQueryableQuery.Execute<UserTeam>()
                .Select(userTeam => new UserTeamDto
                {
                    UserId = userTeam.UserId,
                    TeamId = userTeam.TeamId
                })
                .ToArrayAsync();

            var stageMarkTeamNames = await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                .Where(str => str.StageMark.StageTasks.Any()
                    && str.StageMark.StageTasks.SelectMany(st => st.UserTasks).Any())
                .Select(str => new StageMarkTeamNameDto
                {
                    TeamId = str.Team.Id,
                    TeamName = str.Team.Name,
                    StageMarkId = str.StageMark.Id,
                })
                .Distinct()
                .ToArrayAsync();

            var userTaskPairs = await _getQueryableQuery.Execute<UserTask>()
                .Where(ut => ut.Task.StageId != null || ut.Task.StageMarkId != null) //todo: to expression
                .GroupBy(ut => new { UserTaskId = ut.Id })
                .Select(group => new TaskUserPairDto
                {
                    UserTaskId = group.Key.UserTaskId,
                    TaskId = group.First().TaskId,
                    UserId = group.First().UserId,
                    UserTaskStatus = group.First().Status
                })
                .ToArrayAsync();

            return userTaskPairs
                .Where(userTaskPair => allTasks.Any(t => t.TaskId == userTaskPair.TaskId))
                .Select(userTaskPair =>
                {
                    var taskInfoDto = allTasks.FirstOrDefault(t => t.TaskId == userTaskPair.TaskId);

                    TeamDto[] teams = null;

                    if (taskInfoDto != null)
                    {
                        if (taskInfoDto.StageMarkId.HasValue)
                        {
                            teams = stageMarkTeamNames
                                .Where(stn => stn.StageMarkId == taskInfoDto.StageMarkId)
                                .Where(stn => userTeams.Any(ut => ut.UserId == userTaskPair.UserId && ut.TeamId == stn.TeamId))
                                .Select(stn => new TeamDto(stn.TeamId, stn.TeamName))
                                .Distinct()
                                .ToArray();
                        }
                    }

                    return new PlanningReportLegendModel(
                      userTaskPair: userTaskPair,
                      taskInfoDto: taskInfoDto,
                      teams: teams);
                })
                .ToArray();
        }
    }
}
