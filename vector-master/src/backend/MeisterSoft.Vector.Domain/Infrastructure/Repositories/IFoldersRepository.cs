using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IFoldersRepository
    {
        Task<bool> HasRootFolderWithSomeName(string folderName);
        Task<bool> HasFolderWithSomeName(string folderName, Guid? parentId);
    }
}
