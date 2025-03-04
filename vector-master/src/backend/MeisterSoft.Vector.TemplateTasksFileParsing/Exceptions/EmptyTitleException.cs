namespace MeisterSoft.Vector.TemplateTasksFileParsing.Exceptions
{
    public class EmptyTitleException : TemplateTasksFileParseException
    {
        public EmptyTitleException(int row, int column) : base($"Empty 'Title' in cell [row={row},column={column}]")
        {

        }
    }
}
