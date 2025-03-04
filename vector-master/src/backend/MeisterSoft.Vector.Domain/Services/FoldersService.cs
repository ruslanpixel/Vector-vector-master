using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Factories;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;

namespace MeisterSoft.Vector.Domain.Services
{
    public sealed class FoldersService : IFoldersService
    {
        private readonly IFoldersRepository _foldersRepository;
        private readonly FoldersFactory _foldersFactory;

        public FoldersService(IFoldersRepository foldersRepository, FoldersFactory foldersFactory)
        {
            _foldersRepository = foldersRepository;
            _foldersFactory = foldersFactory;
        }

        public async Task Update(Folder folder, string newFolderName)
        {
            bool hasFolderWithSomeName =
                await _foldersRepository.HasFolderWithSomeName(newFolderName, folder.ParentId);

            if (hasFolderWithSomeName)
                throw new BadRequestException("Dublicate folder name");

            folder.Update(newFolderName);
        }

        public void Delete(Folder folder)
        {
            folder.Delete();
        }

        public Folder AddSubFolder(Folder parentFolder, string subfolderName)
        {
            return parentFolder.AddSubFolder(subfolderName);
        }

        public async Task<Folder> AddRootFolder(string folderName)
        {
            return await _foldersFactory.CreateRootFolder(folderName);
        }
    }
}
