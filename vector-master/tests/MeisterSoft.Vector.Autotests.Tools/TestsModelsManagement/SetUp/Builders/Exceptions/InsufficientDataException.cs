using System;

namespace MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders.Exceptions
{
    public class InsufficientDataException : Exception
    {
        private string innerMessage;
        public InsufficientDataException(Type generatedEntityType)
        {
            innerMessage = GetMesage(generatedEntityType);
        }

        public override string Message => base.Message + innerMessage;

        private string GetMesage(Type generatedEntityType)
        {
            return $"Required data for getting or creating new '{generatedEntityType.Name}' object was not transfered!";
        }
    }
}
