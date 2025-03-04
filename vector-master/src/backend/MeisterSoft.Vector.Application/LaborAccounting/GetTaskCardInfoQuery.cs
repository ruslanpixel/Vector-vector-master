using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.LaborAccounting
{
    public sealed class GetTaskCardInfoQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly AvailableTimeService _availableTimeService;

        public GetTaskCardInfoQuery(IExistsQuery existsQuery,
            ICurrentUserStorage currentUserStorage,
            IGetQueryableQuery getQueryableQuery,
            AvailableTimeService availableTimeService)
        {
            _existsQuery = existsQuery;
            _currentUserStorage = currentUserStorage;
            _getQueryableQuery = getQueryableQuery;
            _availableTimeService = availableTimeService;
        }

        public async Task<TaskCardInfoModel> ExecuteAsync(GetTaskCardInfoQueryModel getTaskCardInfoQueryModel)
        {
            Guid userTaskId = getTaskCardInfoQueryModel.UserTaskId;
            DateTime date = getTaskCardInfoQueryModel.Date.Date;

            if (await _existsQuery.ExecuteAsync<UserTask>(userTaskId) == false)
                throw new EntityNotFoundException<UserTask>(userTaskId);

            var currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var taskCardInfoModel = await _getQueryableQuery.Execute<UserTask>()
                .Where(userTask => userTask.Id == userTaskId)
                .Select(userTask => new TaskCardInfoModel
                {
                    PlannedMinutes = userTask.UserTaskRelations.Where(utr => utr.Date.Date == date).Sum(utr => utr.PlannedMinutes),
                    ActualMinutes = userTask.UserTaskRelations.Where(utr => utr.Date.Date == date).Sum(utr => utr.ActualMinutes),
                    UserId = userTask.UserId,
                })
                .FirstAsync();

            if (taskCardInfoModel.UserId != currentUserId)
                throw new ForbiddenException("UserTask belongs to another User.");

            taskCardInfoModel.AvailableActualMinutes =
                await _availableTimeService.GetAvailableActualMinutes(currentUserId, date);

            return taskCardInfoModel;
        }
    }
}
