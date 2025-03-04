using ClosedXML.Excel;
using System;

namespace MeisterSoft.Vector.Application.ExcelReports
{
    public static class XLCellExtensions
    {
        public static void WriteTime(this IXLCell cell, int minutes)
        {
            cell
                .SetValue(TimeSpan.FromMinutes(minutes))
                .SetDataType(XLDataType.TimeSpan);
        }
    }
}
