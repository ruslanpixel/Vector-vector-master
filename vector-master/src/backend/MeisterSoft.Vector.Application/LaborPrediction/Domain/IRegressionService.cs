using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    public interface IRegressionService
    {
        float Predict(float[] values, IEnumerable<(float[] values, float result)> samples);
    }
}
