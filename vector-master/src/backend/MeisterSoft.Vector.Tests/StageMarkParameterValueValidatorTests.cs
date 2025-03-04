using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using System.Collections.Generic;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public sealed class StageMarkParameterValueValidatorTests
    {
        [Theory]
        [MemberData(nameof(Data))]
        public void Tests(
            int? value,
            MarkParameterType type,
            KeyValuePair<string, int>[] availableValues,
            bool isEnabled,
            bool expectedResult)
        {
            // Arrange
            var stageMarkParameterValueValidator = new StageMarkParameterValueValidator(
                type,
                availableValues,
                isEnabled);

            // Act
            var actualResult = stageMarkParameterValueValidator.IsValid(value);

            // Assert
            Assert.Equal(expectedResult, actualResult);
        }

        private static readonly int anyValue = 5;
        private static readonly int anyDiferentDictionaryValue = 7;
        private static readonly MarkParameterType anyType = MarkParameterType.Number;

        public static IEnumerable<object[]> Data =>
          new List<object[]>
          {
                new object[]
                {
                    anyValue, // value
                    MarkParameterType.Number, // type
                    Create(), // availableValues
                    true, // isEnabled
                    true // expectedResult
                },
                new object[]
                {
                    anyValue, // value
                    MarkParameterType.Dictionary, // type
                    Create(new KeyValuePair<string, int>("A", anyValue)), // availableValues
                    true, // isEnabled
                    true // expectedResult
                },
                new object[]
                {
                    anyValue, // value
                    MarkParameterType.Dictionary, // type
                    Create(new KeyValuePair<string, int>("A", anyDiferentDictionaryValue)), // availableValues
                    true, // isEnabled
                    false // expectedResult
                },
                new object[]
                {
                    null, // value
                    anyType, // type
                    Create(), // availableValues
                    true, // isEnabled
                    false // expectedResult
                },
                new object[]
                {
                    anyValue, // value
                    MarkParameterType.Number, // type
                    Create(), // availableValues
                    false, // isEnabled
                    true // expectedResult
                },
                new object[]
                {
                    anyValue, // value
                    MarkParameterType.Dictionary, // type
                    Create(new KeyValuePair<string, int>("A", anyValue)), // availableValues
                    false, // isEnabled
                    true // expectedResult
                },
                new object[]
                {
                    anyValue, // value
                    MarkParameterType.Dictionary, // type
                    Create(new KeyValuePair<string, int>("A", anyDiferentDictionaryValue)), // availableValues
                    false, // isEnabled
                    false // expectedResult
                },
                new object[]
                {
                    null, // value
                    anyType, // type
                    Create(), // availableValues
                    false, // isEnabled
                    true // expectedResult
                },

          };

        private static KeyValuePair<string, int>[] Create(params KeyValuePair<string, int>[] keyValuePairs)
        {
            return keyValuePairs;
        }
    }
}
