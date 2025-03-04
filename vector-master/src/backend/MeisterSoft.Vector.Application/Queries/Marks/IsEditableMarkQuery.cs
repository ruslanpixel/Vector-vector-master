using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Domain.Marks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Marks
{
    public class IsEditableMarkQuery
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public IsEditableMarkQuery(
            ICurrentUserStorage currentUserStorage,
            IGetQueryableQuery getQueryableQuery)
        {
            _currentUserStorage = currentUserStorage;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<bool> ExecuteAsync(Guid markId)
        {
            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            return await _getQueryableQuery.Execute<MarkTeamRelation>()
                 .Where(r => r.MarkId == markId)
                 .Select(r => r.Team)
                 .SelectMany(t => t.Users)
                 .Select(u => u.UserId)
                 .Distinct()
                 .ContainsAsync(currentUser.Id);
        }
    }
}
