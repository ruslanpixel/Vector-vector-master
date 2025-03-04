using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Queries.UserTasks
{
    public class GetUserTaskStatusQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetUserTaskStatusQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<UserTaskStatusModel> ExecuteAsync(GetUserTaskStatusQueryModel getUserTaskStatusModel)
        {
            Guid taskId = getUserTaskStatusModel.TaskId.GetValueOrDefault();
            Guid userId = getUserTaskStatusModel.UserId.GetValueOrDefault();

            UserTaskStatus status = await _getQueryableQuery.Execute<UserTask>()
                .Where(ut => ut.TaskId == taskId && ut.UserId == userId)
                .Select(ut => ut.Status)
                .FirstOrDefaultAsync();

            return new UserTaskStatusModel
            {
                Status = status
            };
        }
    }
}
