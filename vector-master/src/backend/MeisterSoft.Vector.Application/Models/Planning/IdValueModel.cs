using System;
using System.Collections;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class IdValueModel
    {
        public Guid? Id { get; set; }

        public string Value { get; set; }

        public IdValueModel()
        {

        }

        public IdValueModel(Guid? id, string value)
        {
            Id = id;
            Value = value;
        }

        public override bool Equals(object obj)
        {
            return obj is IdValueModel model && Id == model.Id;
        }

        public override int GetHashCode()
        {
            return Id?.GetHashCode() ?? 0;
        }
    }

    public class IdValueModelEqualityComparer : IEqualityComparer<IdValueModel>
    {
        public bool Equals(IdValueModel x, IdValueModel y)
        {
            return x.Id == y.Id;
        }

        public int GetHashCode(IdValueModel obj)
        {
            return obj.GetHashCode();
        }
    }
}
