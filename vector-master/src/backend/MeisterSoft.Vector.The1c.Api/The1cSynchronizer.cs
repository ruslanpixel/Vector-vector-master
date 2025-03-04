using MeisterSoft.Common;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Infrastructure;
using MeisterSoft.Vector.The1c.Api.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api
{
    public sealed class The1cSynchronizer
    {
        private readonly DefaultContext _context;
        private readonly IZupClientFactory _zupClientFactory;
        private readonly ZupSettingsService _zupSettingsService;
        private readonly SynchronizationStatusService _synchronizationStatusService;

        public The1cSynchronizer(
            DefaultContext context,
            IZupClientFactory zupClientFactory,
            ZupSettingsService zupSettingsService,
            SynchronizationStatusService synchronizationStatusService)
        {
            _context = context;
            _zupClientFactory = zupClientFactory;
            _zupSettingsService = zupSettingsService;
            _synchronizationStatusService = synchronizationStatusService;
        }

        public async Task Synchronize(ZupSettingsModel zupSettingsModel)
        {
            //todo: добавить блокировку

            await _synchronizationStatusService.SetSynchronizationStatus(The1cSynchronizationStatus.Running);

            try
            {
                var zupClient = _zupClientFactory.Create(zupSettingsModel);

                var metadata = await zupClient.GetMetadata();
                metadata.Validate();

                await SynchronizeCounterparties(zupClient);
            }
            catch
            {
                throw;
            }
            finally
            {
                await _synchronizationStatusService.SetSynchronizationStatus(The1cSynchronizationStatus.NotRunning);
            }
        }

        private async Task SynchronizeCounterparties(IZupClient zupClient)
        {
            var entries = await zupClient.GetAllCounterpartiesAsync();

            IEnumerable<Counterparty> entitiesFrom1c = entries
                .Where(e => e != null)
                .Select(e => new Counterparty(
                    id: e.Id,
                    legalStatus: GetLegalStatus(e.LegalStatus),
                    fullName: e.FullName,
                    description: e.Description,
                    taxpayerNumber: e.TaxpayerNumber,
                    industrialEnterprisesClassifier: e.IndustrialEnterprisesClassifier,
                    isDeleted: e.IsDeleted))
                .ToList();

            IEnumerable<Counterparty> entitiesFromDb = await _context.Counterparties.ToListAsync();

            await CollectionComparer<Counterparty, Guid>
                .Initialize(keyFunc: c => c.Id, source: entitiesFromDb, target: entitiesFrom1c)
                .Create(c => _context.Counterparties.Add(c))
                .Update((entityFromDb, entityFrom1c) =>
                {
                    entityFromDb.Update(
                    legalStatus: entityFrom1c.LegalStatus,
                    fullName: entityFrom1c.FullName,
                    description: entityFrom1c.Description,
                    taxpayerNumber: entityFrom1c.TaxpayerNumber,
                    industrialEnterprisesClassifier: entityFrom1c.IndustrialEnterprisesClassifier,
                    isDeleted: entityFrom1c.IsDeleted);
                })
                .ProcessAsync();

            await _context.SaveChangesAsync();
        }

        private static LegalStatus GetLegalStatus(string legalStatus)
        {
            if (legalStatus == "ФизическоеЛицо")
                return LegalStatus.Individual;

            if (legalStatus == "ЮридическоеЛицо")
                return LegalStatus.Legal;

            return default;
        }
    }
}
