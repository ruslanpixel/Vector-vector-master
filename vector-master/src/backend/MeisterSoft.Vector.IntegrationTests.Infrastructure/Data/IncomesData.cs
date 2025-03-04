using MeisterSoft.Common.IntegrationTests;
using System;
using System.Collections.Generic;
using System.Text;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Data
{
    public class IncomesData : BaseData
    {
        public readonly IncomePutModel putIncome = new IncomePutModel
        {
            Name = "newName",
            Amount = 33333
        };

        public readonly IncomePostModel income1 = new IncomePostModel
        {
            Name = "Income1",
            Amount = 111
        };

        public readonly IncomePostModel income2 = new IncomePostModel
        {
            Name = "Income2",
            Amount = 222
        };
    }
}
