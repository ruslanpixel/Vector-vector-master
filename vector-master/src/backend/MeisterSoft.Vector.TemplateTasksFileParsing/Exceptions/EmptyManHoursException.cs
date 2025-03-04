namespace MeisterSoft.Vector.TemplateTasksFileParsing.Exceptions
{
    public sealed class EmptyManHoursException : TemplateTasksFileParseException
    {
        public EmptyManHoursException(int row, int column) : base($"Invalid 'ManHours' in cell [row={row},column={column}]")
        {

        }
    }
}
