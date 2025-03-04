namespace MeisterSoft.Vector.TemplateTasksFileParsing.Exceptions
{
    public class InvalidCompletionPercentageException : TemplateTasksFileParseException
    {
        public InvalidCompletionPercentageException(int row, int column) : base($"Invalid 'CompletionPercentage' in cell [row={row},column={column}]")
        {

        }
    }
}
