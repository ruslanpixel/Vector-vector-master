namespace MeisterSoft.Vector.TemplateTasksFileParsing.Exceptions
{
    public class InvalidHeaderException : TemplateTasksFileParseException
    {
        public InvalidHeaderException(int row, int column) : base($"Invalid header in cell [row={row},column={column}]")
        {

        }
    }
}
