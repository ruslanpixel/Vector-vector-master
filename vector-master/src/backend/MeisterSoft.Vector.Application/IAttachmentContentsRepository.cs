using System;
using System.IO;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    //todo: перенести в Infrastructure.Repositories после изменения зависимостей
    public interface IAttachmentContentsRepository
    {
        Task<Stream> GetAttachmentContent(Guid attachmentId);
        Task AddAttachmentContent(Guid id, Stream steam);
        Task DeleteAttachmentContent(Guid attachmentId);
        Task DeleteManyAttachmentContents(Guid[] deletedAttachmentIds);
    }
}
