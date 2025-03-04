using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure
{
    public interface IDomainSchemeTimeService
    {
        Task<int> GetSchemeTime();
    }
}
