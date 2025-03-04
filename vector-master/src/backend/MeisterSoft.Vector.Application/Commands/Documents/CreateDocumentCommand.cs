using System.IO;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using Microsoft.AspNetCore.Http;

namespace MeisterSoft.Vector.Application.Commands.Documents
{
    public sealed class CreateDocumentCommand
    {
        private readonly ICreateCommand _createCommand;
        private readonly IDocumentContentsRepository _documentContentsRepository;

        public CreateDocumentCommand(
            ICreateCommand createCommand,
            IDocumentContentsRepository documentContentsRepository)
        {
            _createCommand = createCommand;
            _documentContentsRepository = documentContentsRepository;
        }

        public async Task<DocumentInfoModel> ExecuteAsync(IFormFile file)
        {
            string name = file.FileName;
            ulong size = (ulong)file.Length;
            string contentType = file.ContentType;

            Document document = new Document(name, size, contentType);

            await _createCommand.ExecuteAsync(document);

            using (Stream stream = file.OpenReadStream())
                await _documentContentsRepository.AddDocumentContent(document.Id, stream);

            return new DocumentInfoModel
            {
                Id = document.Id,
                Name = document.Name,
                Size = size
            };
        }
    }
}
