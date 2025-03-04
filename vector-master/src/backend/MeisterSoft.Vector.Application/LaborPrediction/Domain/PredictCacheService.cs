using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    public class PredictCacheService
    {
        private readonly IMemoryCache _memoryCache;

        public PredictCacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public bool TryGet(float[] values, List<(float[] values, float result)> samples, out float result)
        {
            var key = CreateKey(values, samples);
            return _memoryCache.TryGetValue(key, out result);
        }

        public void Add(float[] values, List<(float[] values, float result)> samples, float result)
        {
            var key = CreateKey(values, samples);
            _memoryCache.Set(key, result);
        }

        private string CreateKey(float[] values, List<(float[] values, float result)> samples)
        {
            var valuesKey = string.Join(',', values);
            var samplesKey = string.Join(',', samples
                .Select(sample => $"{string.Join(',', sample.values)},{sample.result}"));
         
            return $"{valuesKey}{samplesKey}";
        }
    }
}