using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.DateComments;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.DateComments
{
    public sealed class GetDateCommentsQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetDateCommentsQuery(
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<DateCommentListModel[]> ExecuteAsync(Guid userTaskId, DateTime date)
        {
            if (await _existsQuery.ExecuteAsync<UserTask>(userTaskId) == false)
                throw new EntityNotFoundException<UserTask>(userTaskId);

            return await _getQueryableQuery.Execute<Comment>()
                .Where(comment => comment.UserTaskRelation.UserTask.Id == userTaskId)
                .Where(comment => comment.UserTaskRelation.Date.Date == date.Date)
                .OrderBy(comment => comment.CreatedDate)
                .Select(comment => new DateCommentListModel
                {
                    Id = comment.Id,
                    CreatedById = comment.CreatedById,
                    Text = comment.Text,
                    CreatedDate = comment.CreatedDate ?? default
                })
                .ToArrayAsync();
        }
    }
}
