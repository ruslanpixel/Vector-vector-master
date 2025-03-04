namespace MeisterSoft.Vector.TemplateTasksFileParsing.Exceptions
{
    public sealed class InvalidNumberException : TemplateTasksFileParseException
    {
        public InvalidNumberException(int row, int column) : base($"Invalid 'Number' in cell [row={row},column={column}]")
        {

        }
    }
}
