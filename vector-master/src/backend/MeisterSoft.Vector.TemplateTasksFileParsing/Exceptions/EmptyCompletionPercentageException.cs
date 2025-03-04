using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.TemplateTasksFileParsing.Exceptions
{
    public class EmptyCompletionPercentageException : TemplateTasksFileParseException
    {
        public EmptyCompletionPercentageException(int row, int column) : base($"Empty 'CompletionPercentage' in cell [row={row},column={column}]")
        {

        }

    }
}
