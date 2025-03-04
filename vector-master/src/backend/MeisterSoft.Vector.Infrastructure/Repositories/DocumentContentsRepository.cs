using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Infrastructure.Minio;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class DocumentContentsRepository : IDocumentContentsRepository
    {
        private readonly IMinioClient _minioClient;

        public DocumentContentsRepository(
            IMinioClient minioClient)
        {
            _minioClient = minioClient;
        }

        public async Task AddDocumentContent(Guid documentId, Stream stream)
        {
            string id = documentId.ToString();

            await _minioClient.Put(id, stream);
        }

        public async Task DeleteDocumentContent(Guid documentId)
        {
            string id = documentId.ToString();

            await _minioClient.Delete(id);
        }

        public async Task<Stream> GetDocumentContent(Guid documentId)
        {
            string id = documentId.ToString();

            return await _minioClient.Get(id);
        }

        public async Task<bool> ExistsDocument(Guid documentId)
        {
            string id = documentId.ToString();

            return await _minioClient.Exists(id);
        }
    }
}
