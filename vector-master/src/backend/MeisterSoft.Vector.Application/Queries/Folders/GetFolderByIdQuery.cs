using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Folders;

namespace MeisterSoft.Vector.Application.Queries.Folders
{
    public class GetFolderByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;

        public GetFolderByIdQuery(IGetByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<FolderModel> ExecuteAsync(Guid folderId)
        {
            Folder folder = await _getByIdQuery.ExecuteAsync<Folder>(folderId);

            if (folder == null)
                throw new EntityNotFoundException<Folder>(folderId);

            return new FolderModel(folder);
        }
    }
}
