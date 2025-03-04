using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos;
using System.Collections.Generic;
using System.IO;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services
{
    public interface ICsvStreamCreator
    {
        Stream CreateCsvStream(IEnumerable<UserAcualHoursRecord> records);
    }
}
