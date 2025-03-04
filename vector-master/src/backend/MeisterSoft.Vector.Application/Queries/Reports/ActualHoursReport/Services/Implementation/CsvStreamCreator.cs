using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services.Implementation
{
    public class CsvStreamCreator : ICsvStreamCreator
    {
        private const string separator = "|";
        private const string dateFormat = "dd.MM.yyyy";
        private const string actualHoursFormat = @"hh\:mm";

        public Stream CreateCsvStream(IEnumerable<UserAcualHoursRecord> records)
        {
            StringBuilder stringBuilder = new StringBuilder();

            foreach (var record in records)
            {
                stringBuilder.AppendLine(string.Join(separator,
                    record.ProviderName,
                    record.UserName,
                    record.DisplayName,
                    record.Date.ToString(dateFormat),
                    TimeSpan.FromMinutes(record.ActualMinutes).ToString(actualHoursFormat)));
            }

            return new MemoryStream(Encoding.UTF8.GetBytes(stringBuilder.ToString()));
        }
    }
}
