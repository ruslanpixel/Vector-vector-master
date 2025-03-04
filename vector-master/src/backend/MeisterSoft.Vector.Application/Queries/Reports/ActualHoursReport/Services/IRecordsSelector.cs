using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services
{
    public interface IRecordsSelector
    {
        Task<IEnumerable<UserAcualHoursRecord>> GetUserRecords(DateTime from, DateTime to);
    }
}
