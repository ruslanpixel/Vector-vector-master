using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Stages
{
    public class GetDocumentsByStageQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly GetDocumentsByQuery _getDocumentsByQuery;

        public GetDocumentsByStageQuery(
            IExistsQuery existsQuery,
            GetDocumentsByQuery getDocumentsByQuery)
        {
            _existsQuery = existsQuery;
            _getDocumentsByQuery = getDocumentsByQuery;
        }

        public async Task<DocumentInfoModel[]> ExecuteAsync(Guid stageId)
        {
            if (await _existsQuery.ExecuteAsync<Stage>(stageId) == false)
                throw new EntityNotFoundException<Stage>(stageId);

            return await _getDocumentsByQuery.ExecuteAsync(condition: dr => dr.StageId == stageId);
        }
    }
}
