using System;

namespace MeisterSoft.Vector.TemplateTasksFileParsing
{
    public abstract class TemplateTasksFileParseException : Exception
    {
        public TemplateTasksFileParseException(string message) : base(message)
        {

        }
    }
}
