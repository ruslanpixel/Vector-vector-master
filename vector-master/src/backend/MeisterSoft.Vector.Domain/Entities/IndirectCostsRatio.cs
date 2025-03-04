using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Domain.Entities
{
    [Owned]
    public class IndirectCostsRatio
    {
        public double Ratio { get; set; } = 1.2; //todo: перенисти в domain.

        public string Description { get; set; }
    }
}
