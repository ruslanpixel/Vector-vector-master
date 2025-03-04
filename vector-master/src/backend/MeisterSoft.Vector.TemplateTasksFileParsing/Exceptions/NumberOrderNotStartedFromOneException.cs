using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.TemplateTasksFileParsing.Exceptions
{
    public sealed class NumberOrderNotStartedFromOneException : TemplateTasksFileParseException
    {
        public NumberOrderNotStartedFromOneException() : base($"Number order not started from '1'")
        {

        }
    }
}
