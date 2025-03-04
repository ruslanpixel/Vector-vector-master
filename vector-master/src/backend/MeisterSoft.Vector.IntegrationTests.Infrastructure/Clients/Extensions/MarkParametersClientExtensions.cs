using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class MarkParametersClientExtensions
    {
        public static async Task<Response<MarkParameterModel>> CreateMarkParameter(
            this MarkParametersClient markParametersClient, MarkModel mark,
            string name = null,
            string description = null,
            string unit = null,
            string variableName = null,
            MarkParameterType? type = null,
            IEnumerable<KeyValuePair<string, int>> availableValues = null)
        {
            return await CreateMarkParameter(markParametersClient, mark.Id, name, description, unit,
                variableName, type, availableValues);
        }

        public static async Task<Response<MarkParameterModel>> CreateMarkParameter(
            this MarkParametersClient markParametersClient, Guid markId,
            string name = null,
            string description = null,
            string unit = null,
            string variableName = null,
            MarkParameterType? type = null,
            IEnumerable<KeyValuePair<string, int>> availableValues = null)
        {
            var model = ModelFactory.Create<CreateMarkParameterModel>();

            model.MarkId = markId;

            if (name != null)
                model.Name = name;

            if (description != null)
                model.Description = description;

            if (unit != null)
                model.Unit = unit;

            if (variableName != null)
                model.VariableName = variableName;

            if (type != null)
                model.Type = type.Value;

            if (availableValues != null)
                model.AvailableValues = availableValues.ToArray();

            return await markParametersClient.CreateMarkParameter(model);
        }

        public static async Task<Response> SetEnabled(this MarkParametersClient markParametersClient,
            MarkModel mark, MarkParameterModel markParameter, bool isEnabled)
        {
            var setEnabledModel = new SetEnabledModel
            {
                IsEnabled = isEnabled,
                MarkId = mark.Id
            };

            return await markParametersClient.SetEnabled(markParameter.Id, setEnabledModel);
        }

        public static async Task<Response> UpdateMarkParameter(this MarkParametersClient markParametersClient,
            MarkParameterModel markParameter,
            string name = null,
            string description = null,
            string unit = null,
            string variableName = null,
            MarkParameterType? type = null,
            IEnumerable<KeyValuePair<string, int>> availableValues = null
            )
        {
            var model = markParameter.ToUpdate();

            if (name != null)
                model.Name = name;

            if (description != null)
                model.Description = description;

            if (unit != null)
                model.Unit = unit;

            if (variableName != null)
                model.VariableName = variableName;

            if (type != null)
                model.Type = type.Value;

            if (availableValues != null)
                model.AvailableValues = availableValues.ToArray();

            return await markParametersClient.UpdateMarkParameter(markParameter.Id, model);
        }
    }
}
