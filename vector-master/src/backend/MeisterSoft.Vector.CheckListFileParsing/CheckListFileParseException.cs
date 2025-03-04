using System;

namespace MeisterSoft.Vector.CheckListFileParsing
{
    public class CheckListFileParseException : Exception
    {
        public CheckListFileParseException(string message) : base(message)
        {
        }
    }
}
