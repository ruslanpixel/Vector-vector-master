using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.TemplateTasksFileParsing.Exceptions
{
    public class InvalidManHoursException : TemplateTasksFileParseException
    {
        public InvalidManHoursException(int row, int column) : base($"Invalid 'ManHours' in cell [row={row},column={column}]")
        {

        }
    }
}
