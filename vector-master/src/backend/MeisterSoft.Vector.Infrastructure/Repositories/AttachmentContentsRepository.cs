using MeisterSoft.Vector.Infrastructure.Minio;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public class AttachmentContentsRepository : IAttachmentContentsRepository
    {
        private readonly IMinioClient _minioClient;

        public AttachmentContentsRepository(IMinioClient minioClient)
        {
            _minioClient = minioClient;
        }

        public async Task<Stream> GetAttachmentContent(Guid attachmentId)
        {
            string id = attachmentId.ToString();

            return await _minioClient.Get(id);
        }

        public async Task AddAttachmentContent(Guid attachmentId, Stream steam)
        {
            string id = attachmentId.ToString();

            await _minioClient.Put(id, steam);
        }

        public async Task DeleteAttachmentContent(Guid attachmentId)
        {
            string id = attachmentId.ToString();

            await _minioClient.Delete(id);
        }

        public async Task DeleteManyAttachmentContents(Guid[] attachmentIds)
        {
            string[] ids = attachmentIds.Select(id => id.ToString()).ToArray();

            await _minioClient.Delete(ids);
        }
    }
}
