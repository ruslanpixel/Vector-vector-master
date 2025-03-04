using ClosedXML.Excel;
using System;
using System.IO;
using static MeisterSoft.Vector.Application.Queries.TotalLaborAccounting.TotalLaborAccountingStringConsts;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public static class Workbook
    {
        public static Stream Create(Action<IXLWorksheet> action)
        {
            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(DefaultWorksheetName);

            action(worksheet);

            worksheet.Columns().AdjustToContents(1, 10, XLWorkbookExtensions.MaxColumnWidthInSymbols);

            return workbook.ToStream();
        }
    }
}
