using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services;
using MeisterSoft.Vector.Domain.Exceptions;
using System.IO;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport
{
    public sealed partial class GetActualHoursReportQuery
    {
        private const string fileName = "Отчёт.csv";

        private readonly IRecordsSelector _recordsSelector;
        private readonly ICsvStreamCreator _csvStreamCreator;

        public GetActualHoursReportQuery(
            IRecordsSelector recordsSelector,
            ICsvStreamCreator csvStreamCreator)
        {
            _recordsSelector = recordsSelector;
            _csvStreamCreator = csvStreamCreator;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(DatePeriodQueryModel datePeriodQueryModel)
        {
            var from = datePeriodQueryModel.From.GetValueOrDefault().Date;
            var to = datePeriodQueryModel.To.GetValueOrDefault().Date;

            if (from > to)
                throw new BadRequestException($"{nameof(DatePeriodQueryModel.From)} " +
                    $"is greater than {nameof(DatePeriodQueryModel.To)}");

            var records = await _recordsSelector.GetUserRecords(from, to);

            var stream = _csvStreamCreator.CreateCsvStream(records);

            return (fileName, stream);
        }
    }
}
