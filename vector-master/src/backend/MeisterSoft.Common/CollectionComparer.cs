using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Common
{
    //todo: It's copy-paste from Auth
    public class CollectionComparer<TEntity, TKey> where TEntity : class
    {
        private readonly Func<TEntity, TKey> _keyFunc;
        private readonly HashSet<TEntity> _source;
        private readonly HashSet<TEntity> _target;
        private readonly List<TEntity> _resultList;
        private Func<TEntity, Task> _createAsync;
        private Func<TEntity, TEntity, Task> _updateAsync;
        private Func<TEntity, Task> _deleteAsync;
        private Action<TEntity> _create;
        private Action<TEntity, TEntity> _update;
        private Action<TEntity> _delete;

        public CollectionComparer(Func<TEntity, TKey> keyFunc, IEnumerable<TEntity> source, IEnumerable<TEntity> target)
        {
            _keyFunc = keyFunc;
            _source = source.Distinct().ToHashSet(GetKey());
            _target = target.Distinct().ToHashSet(GetKey());
            _resultList = new List<TEntity>();
        }

        public static CollectionComparer<TEntity, TKey> Initialize(Func<TEntity, TKey> keyFunc,
            IEnumerable<TEntity> source, IEnumerable<TEntity> target)
        {
            return new CollectionComparer<TEntity, TKey>(keyFunc, source, target);
        }

        public CollectionComparer<TEntity, TKey> Create(Action<TEntity> action)
        {
            _create = action;

            return this;
        }

        public CollectionComparer<TEntity, TKey> Update(Action<TEntity, TEntity> action)
        {
            _update = action;

            return this;
        }

        public CollectionComparer<TEntity, TKey> Delete(Action<TEntity> action)
        {
            _delete = action;

            return this;
        }

        public CollectionComparer<TEntity, TKey> CreateAsync(Func<TEntity, Task> action)
        {
            _createAsync = action;

            return this;
        }

        public CollectionComparer<TEntity, TKey> UpdateAsync(Func<TEntity, TEntity, Task> action)
        {
            _updateAsync = action;

            return this;
        }

        public CollectionComparer<TEntity, TKey> DeleteAsync(Func<TEntity, Task> action)
        {
            _deleteAsync = action;

            return this;
        }

        public async Task<CollectionComparer<TEntity, TKey>> ProcessAsync()
        {
            await PerformRemoval();
            await PerformUpdate();
            await PerformCreation();

            return this;
        }

        public IEnumerable<TEntity> GetResult()
        {
            return _resultList;
        }

        private async Task PerformCreation()
        {
            if (_createAsync != null || _create != null)
            {
                var source = _target.Select(entity => new
                {
                    _keyFunc,
                    entity
                }).Where(a => !_source.Select(_keyFunc).Contains(a._keyFunc(a.entity))).Select(a => a.entity)
                    .ToHashSet(GetKey());
                foreach (var entity in source)
                {
                    if (_createAsync != null)
                        await _createAsync(entity);
                    else
                        _create(entity);

                    _resultList.Add(entity);
                }
            }
        }

        private async Task PerformUpdate()
        {
            if (_updateAsync != null || _update != null)
            {
                var target = _target.Select(entity => new
                {
                    _keyFunc,
                    entity
                }).Where(a => _source.Select(_keyFunc).Contains(a._keyFunc(a.entity))).Select(a => a.entity)
                    .ToHashSet(GetKey());
                foreach (var entity in target)
                {
                    var source = _source.First(a =>
                        _target.Where(b => b == entity)
                            .Contains(a,
                                new KeyComparer<TEntity, TKey>(
                                    _keyFunc))); //TODO: Скорее всего есть более оптимальное решение

                    if (_updateAsync != null)
                        await _updateAsync(source, entity);
                    else
                        _update(source, entity);

                    _resultList.Add(source);
                }
            }
        }

        private async Task PerformRemoval()
        {
            if (_deleteAsync != null || _delete != null)
            {
                var target = _source.Select(entity => new
                {
                    _keyFunc,
                    entity
                }).Where(a => !_target.Select(_keyFunc).Contains(a._keyFunc(a.entity))).Select(a => a.entity)
                    .ToHashSet(GetKey());
                foreach (var entity in target)
                {
                    if (_deleteAsync != null)
                        await _deleteAsync(entity);
                    else
                        _delete(entity);
                }
            }
        }

        private KeyComparer<TEntity, TKey> GetKey() => new KeyComparer<TEntity, TKey>(_keyFunc);
    }
}
