using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Application.Queries.Projects
{
    public sealed class GetDocumentsByProjectQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly GetDocumentsByQuery _getDocumentsByQuery;

        public GetDocumentsByProjectQuery(
            IExistsQuery existsQuery,
            GetDocumentsByQuery getDocumentsByQuery)
        {
            _existsQuery = existsQuery;
            _getDocumentsByQuery = getDocumentsByQuery;
        }

        public async Task<DocumentInfoModel[]> ExecuteAsync(Guid projectId)
        {
            if (await _existsQuery.ExecuteAsync<Project>(projectId) == false)
                throw new EntityNotFoundException<Project>(projectId);

            return await _getDocumentsByQuery.ExecuteAsync(condition: dr => dr.ProjectId == projectId);
        }
    }
}
