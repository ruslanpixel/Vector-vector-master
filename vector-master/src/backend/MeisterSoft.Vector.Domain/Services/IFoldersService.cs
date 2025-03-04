using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Domain.Services
{
    public interface IFoldersService
    {
        Task Update(Folder folder, string newFolderName);
        void Delete(Folder folder);
        Folder AddSubFolder(Folder parentFolder, string subfolderName);
        Task<Folder> AddRootFolder(string folderName);
    }
}