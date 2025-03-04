using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Folders;
using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Commands.Folders
{
    public class UpdateFolderCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IFoldersService _foldersService;
        private readonly IUpdateCommand _updateCommand;

        public UpdateFolderCommand(
            IGetByIdQuery getByIdQuery,
            IFoldersService foldersService,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _foldersService = foldersService;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid folderId, UpdateFolderModel updateFolderModel)
        {
            string name = updateFolderModel.Name;

            Folder folder = await _getByIdQuery.ExecuteAsync<Folder>(folderId);

            if (folder == null)
                throw new EntityNotFoundException<Folder>(folderId);

            await _foldersService.Update(folder, newFolderName: name);

            await _updateCommand.ExecuteAsync(folder);
        }
    }
}
