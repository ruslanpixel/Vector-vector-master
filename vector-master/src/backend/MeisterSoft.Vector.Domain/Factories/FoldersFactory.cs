using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Factories
{
    public class FoldersFactory
    {
        private readonly IFoldersRepository _foldersRepository;

        public FoldersFactory(IFoldersRepository foldersRepository)
        {
            _foldersRepository = foldersRepository;
        }

        public async Task<Folder> CreateRootFolder(string folderName)
        {
            var hasRootFolderWithSomeName = await _foldersRepository.HasRootFolderWithSomeName(folderName);

            if (hasRootFolderWithSomeName)
                throw new BadRequestException("Dublicate folder name");

            Folder folder = new Folder(folderName);

            return folder;
        }
    }
}
