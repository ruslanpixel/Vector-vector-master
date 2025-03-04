using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public class FoldersRepository : IFoldersRepository
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public FoldersRepository(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<bool> HasFolderWithSomeName(string folderName, Guid? parentId)
        {
            return await _getQueryableQuery.Execute<Folder>()
               .Where(folder => folder.ParentId == parentId)
               .Select(folder => folder.Name)
               .ContainsAsync(folderName);
        }

        public async Task<bool> HasRootFolderWithSomeName(string folderName)
        {
            return await HasFolderWithSomeName(folderName, null);
        }
    }
}
