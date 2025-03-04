using System;

namespace MeisterSoft.Vector.Application.LaborAccounting.Services
{
    public class StageIndexElementModel
    {
        public Guid Id { get; set; }

        public StageIndexElementModel[] Children { get; set; } = new StageIndexElementModel[0];

        public StageIndexElementModel()
        {

        }

        public StageIndexElementModel(Guid id)
        {
            Id = id;
        }
    }
}