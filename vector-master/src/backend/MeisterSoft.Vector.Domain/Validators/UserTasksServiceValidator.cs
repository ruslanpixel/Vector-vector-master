using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Domain.Validators
{
    public sealed class UserTasksServiceValidator
    {
        private UserTasksService _userTasksService;

        public UserTasksServiceValidator(UserTasksService userTasksService)
        {
            _userTasksService = userTasksService;
        }

        public async Task ContainsTeamOnStageMark(Guid teamId, Guid stageMarkId)
        {
            bool teamContainsOnStageMark =
                await _userTasksService.StageMarksRepository.ContainsTeamOnStageMark(teamId, stageMarkId);

            if (teamContainsOnStageMark == false)
                throw new BadRequestException("Team not contains on it stageMark or user not contains in team!");
        }

        public async Task ContainsUserInTeam(Guid userId, Guid teamId)
        {
            bool containsUserInTeam = await _userTasksService.TeamsRepository.ContainsUserInTeam(userId, teamId);

            if (containsUserInTeam == false)
                throw new BadRequestException("Team not contains on it stageMark or user not contains in team!");
        }

        public async Task CanBeSetPlannedTime(Guid userId, Guid taskId, DateTime date, int newPlannedMinutes)
        {
            int currentPlannedMinutes = await _userTasksService.UserTasksRepository.GetCurrentPlannedMinutes(userId, taskId, date);
            int availablePlannedMinutes = await _userTasksService.AvailableTimeService.GetAvailablePlannedMinutes(userId, date);
            int increasedPlannedMinutes = newPlannedMinutes - currentPlannedMinutes;

            var totalPlannedTimeMoreThenAvaliable = increasedPlannedMinutes > availablePlannedMinutes;

            if (totalPlannedTimeMoreThenAvaliable)
                throw new BadRequestException("Cannot set planned time more than avaliable (for all tasks).");
        }

        public async Task CanBeSetActualTime(Guid userId, Guid taskId, DateTime date, int newActualMinutes)
        {
            int currentActualMinutes = await _userTasksService.UserTasksRepository.GetCurrentActualMinutes(userId, taskId, date);
            int availableActualMinutes = await _userTasksService.AvailableTimeService.GetAvailableActualMinutes(userId, date);
            int increasedActualMinutes = newActualMinutes - currentActualMinutes;

            var totalActualTimeMoreThenAvaliable = increasedActualMinutes > availableActualMinutes;

            if (totalActualTimeMoreThenAvaliable)
                throw new BadRequestException("Cannot set actual time more than avaliable (for all tasks).");
        }
    }
}
