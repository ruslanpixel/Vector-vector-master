namespace MeisterSoft.Vector.TemplateTasksFileParsing.Exceptions
{
    public sealed class InvalidNumberOrderException : TemplateTasksFileParseException
    {
        public InvalidNumberOrderException(int expectedNumber) : base($"Invalid number order '{expectedNumber}'")
        {

        }
    }
}
