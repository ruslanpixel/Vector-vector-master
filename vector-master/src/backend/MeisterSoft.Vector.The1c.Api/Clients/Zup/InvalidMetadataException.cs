using System;

namespace MeisterSoft.Vector.The1c.Api
{
    public class InvalidMetadataException : Exception
    {
        public string AdditionalInfo { get; }

        public InvalidMetadataException(string additionalInfo)
        {
            AdditionalInfo = additionalInfo;
        }
    }
}