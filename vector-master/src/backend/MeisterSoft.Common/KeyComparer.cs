using System;
using System.Collections.Generic;

namespace MeisterSoft.Common
{
    //todo: It's copy-paste from Auth
    public class KeyComparer<TModel, TKey> : IEqualityComparer<TModel> where TModel : class
    {
        private readonly Func<TModel, TKey> _action;

        public KeyComparer(Func<TModel, TKey> action)
        {
            _action = action;
        }

        public bool Equals(TModel x, TModel y)
        {
            return _action(x).Equals(_action(y));
        }

        public int GetHashCode(TModel obj)
        {
            return obj.GetHashCode();
        }
    }
}
