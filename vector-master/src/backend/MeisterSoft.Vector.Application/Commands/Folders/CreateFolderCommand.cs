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
    public class CreateFolderCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IFoldersService _foldersService;
        private readonly IUpdateCommand _updateCommand;
        private readonly ICreateCommand _createCommand;

        public CreateFolderCommand(
            IGetByIdQuery getByIdQuery,
            IFoldersService foldersService,
            IUpdateCommand updateCommand,
            ICreateCommand createCommand)
        {
            _getByIdQuery = getByIdQuery;
            _foldersService = foldersService;
            _updateCommand = updateCommand;
            _createCommand = createCommand;
        }

        public async Task<FolderModel> ExecuteAsync(CreateFolderModel createFolderModel, Guid? parentId = null)
        {
            string folderName = createFolderModel.Name;

            if (parentId.HasValue)
            {
                Folder parentFolder = await _getByIdQuery.ExecuteAsync<Folder>(parentId.Value,
                    $"{nameof(Folder.Marks)}",
                    $"{nameof(Folder.Children)}");

                if (parentFolder == null)
                    throw new EntityNotFoundException<Folder>(parentId.Value);

                var createdfolder = _foldersService.AddSubFolder(parentFolder, subfolderName: folderName);

                await _updateCommand.ExecuteAsync(parentFolder);

                return new FolderModel(createdfolder);
            }
            else
            {
                Folder folder = await _foldersService.AddRootFolder(folderName);

                await _createCommand.ExecuteAsync(folder);

                return new FolderModel(folder);
            }
        }
    }
}
