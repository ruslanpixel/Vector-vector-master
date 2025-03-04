using MeisterSoft.Vector.Application.Models.Planning;
using System;

namespace MeisterSoft.Vector.Application.LaborAccounting.Models
{
    public class ValidFilterValuesModel
    {
        public IdValueModel[] Projects { get; set; }

        public Guid[] MarkIds { get; set; }

        public Guid[] AuthorIds { get; set; }
    }
}