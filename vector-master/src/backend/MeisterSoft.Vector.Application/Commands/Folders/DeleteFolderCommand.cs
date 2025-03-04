using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Commands.Folders
{
    public class DeleteFolderCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IFoldersService _foldersService;
        private readonly IUpdateCommand _updateCommand;

        public DeleteFolderCommand(
            IGetByIdQuery getByIdQuery,
            IFoldersService foldersService,
            IUpdateCommand updateCommand)
        {

            _getByIdQuery = getByIdQuery;
            _foldersService = foldersService;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid folderId)
        {
            Folder folder = await _getByIdQuery.ExecuteAsync<Folder>(folderId, 
                $"{nameof(Folder.Marks)}",
                $"{nameof(Folder.Children)}");

            if (folder == null)
                throw new EntityNotFoundException<Folder>(folderId);

            _foldersService.Delete(folder);

            await _updateCommand.ExecuteAsync(folder);
        }
    }
}
