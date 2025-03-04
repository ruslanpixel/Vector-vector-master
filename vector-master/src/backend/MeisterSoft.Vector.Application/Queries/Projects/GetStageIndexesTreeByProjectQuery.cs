using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using Newtonsoft.Json.Linq;
using MeisterSoft.Vector.Application.Helpers;

namespace MeisterSoft.Vector.Application.Queries.Projects
{
    public class GetStageIndexesTreeByProjectQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;

        public GetStageIndexesTreeByProjectQuery(
            AccessToProjectChecker accessToProjectChecker,
            IGetByIdQuery getByIdQuery)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getByIdQuery = getByIdQuery;
        }

        public async Task<JToken> ExecuteAsync(Guid projectId)
        {
            var project = await _getByIdQuery.ExecuteAsync<Project>(projectId);

            if (project == null)
                throw new NotFoundException($"Project with id = '{projectId}' not found");

            await _accessToProjectChecker.CheckAccessByProject(projectId);

            return SafeParseToJToken(project.StageIndexesTree);
        }

        private static JToken SafeParseToJToken(string json)
        {
            if (json == null)
                return null;

            try
            {
                return JToken.Parse(json);
            }
            catch
            {

            }

            return null;
        }
    }
}
