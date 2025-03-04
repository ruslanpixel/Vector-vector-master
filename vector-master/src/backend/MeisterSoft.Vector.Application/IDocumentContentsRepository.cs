using System;
using System.IO;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application
{
    //todo: перенести в Infrastructure.Repositories после изменения зависимостей
    public interface IDocumentContentsRepository
    {
        Task<Stream> GetDocumentContent(Guid documentId);
        Task AddDocumentContent(Guid documentId, Stream steam);
        Task DeleteDocumentContent(Guid documentId);
        Task<bool> ExistsDocument(Guid documentId);
    }
}
