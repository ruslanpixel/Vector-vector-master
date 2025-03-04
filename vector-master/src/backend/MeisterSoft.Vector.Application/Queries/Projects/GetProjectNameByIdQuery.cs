using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Projects
{
    public sealed class GetProjectNameByIdQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetProjectNameByIdQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<string> ExecuteAsync(Guid projectId)
        {
            return await _getQueryableQuery.Execute<Project>()
                .Where(project => project.Id == projectId)
                .Select(project => project.Name)
                .FirstOrDefaultAsync();
        }
    }
}
