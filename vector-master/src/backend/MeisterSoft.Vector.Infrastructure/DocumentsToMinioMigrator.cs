using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public class DocumentsToMinioMigrator
    {
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IDocumentContentsRepository _documentContentsRepository;
        private readonly ISettingsService _settingsService;

        public DocumentsToMinioMigrator(
            IGetQueryableQuery getQueryableQuery,
            IDocumentContentsRepository documentContentsRepository,
            ISettingsService settingsService)
        {
            _getQueryableQuery = getQueryableQuery;
            _documentContentsRepository = documentContentsRepository;
            _settingsService = settingsService;
        }

        public async Task MigrateAsync()
        {
            Log.Information($"Migration of move documents from database to minio started");

            if (await IsDocumentsAlreadyMigrated())
            {
                Log.Information($"Migration already done");

                return;
            }

            var documentIds = await _getQueryableQuery.Execute<Document>()
                .Select(d => d.Id)
                .ToArrayAsync();

            Log.Information($"Documents count to migrate: {documentIds.Length}");

            foreach (Guid documentId in documentIds)
            {
                if (await _documentContentsRepository.ExistsDocument(documentId))
                {
                    Log.Information($"Document with id='{documentId}' in minio already exsists");

                    continue;
                }

                byte[] content = await _getQueryableQuery.Execute<Document>()
                    .Where(d => d.Id == documentId)
                    .Select(d => d.Content)
                    .FirstOrDefaultAsync();

                if (content == null)
                {
                    Log.Information($"Document with id='{documentId}' has content equal to NULL");

                    continue;
                }

                Log.Information($"Document with id='{documentId}' has content size = {content.Length} in bytes");

                using (var stream = new MemoryStream(content))
                    await _documentContentsRepository.AddDocumentContent(documentId, stream);
            }

            Log.Information($"Migration that moves documents from database to minio finished");

            await SetDocumentsAlreadyMigratedFlag();

            Log.Information($"Flag of documents migration done set");
        }

        private async Task<bool> IsDocumentsAlreadyMigrated()
        {
            string value = await _settingsService.GetSetting(EnvironmentParameterName.DocumentsMigrationCompleted);

            if (value == null)
                return false;

            if (bool.TryParse(value, out bool result))
                return result;

            return false;
        }

        private async Task SetDocumentsAlreadyMigratedFlag()
        {
            await _settingsService.SetSetting(EnvironmentParameterName.DocumentsMigrationCompleted, true.ToString());
        }
    }
}
