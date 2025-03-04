using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public static class XLWorkbookExtensions
    {
        public const int MaxColumnWidthInSymbols = 100;
        public const int MinRowHeightInPixels = 20;
        public const int MaxRowHeightInPixels = 20;

        public static Stream ToStream(this XLWorkbook workbook)
        {
            if (workbook == null)
                throw new ArgumentNullException(nameof(workbook));

            MemoryStream memoryStream = new MemoryStream();
            workbook.SaveAs(memoryStream);

            memoryStream.Seek(0, SeekOrigin.Begin);

            return memoryStream;
        }

        public static void AddLegend(this IXLWorksheet worksheet, Dictionary<string, object> legendItemsDictionary,
            int positionColum, int positionRow)
        {
            if (worksheet == null)
                throw new ArgumentNullException(nameof(worksheet));

            if (legendItemsDictionary == null)
                throw new ArgumentNullException(nameof(legendItemsDictionary));

            if (positionColum < 1)
                throw new ArgumentException(nameof(positionColum));

            if (positionRow < 1)
                throw new ArgumentException(nameof(positionRow));

            var legendItems = legendItemsDictionary.ToList();

            for (int i = 0; i < legendItems.Count; i++)
            {
                worksheet.Cell(positionRow + i, positionColum).SetValue(legendItems[i].Key);
                worksheet.Cell(positionRow + i, positionColum + 1).SetValue(legendItems[i].Value);
            }

            var legendRange = worksheet.Range(positionRow, positionColum, positionRow + legendItems.Count - 1, positionColum + 1);

            for (int i = 0; i < legendItems.Count; i++)
            {
                worksheet.Cell(positionRow + i, positionColum).SetValue(legendItems[i].Key);
                worksheet.Cell(positionRow + i, positionColum + 1).SetValue(legendItems[i].Value);
                worksheet.Cell(positionRow + i, positionColum + 1).Style.Alignment
                    .SetHorizontal(XLAlignmentHorizontalValues.Right);
            }

            legendRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            var legendTitlesRange = legendRange.Range(1, 1, legendItems.Count, 1);
            legendTitlesRange.Style.Fill.BackgroundColor = XLColor.Black;
            legendTitlesRange.Style.Font.SetBold();
            legendTitlesRange.Style.Font.SetFontColor(XLColor.White);
        }

        public static void AddSimpleTable(this IXLWorksheet worksheet, (string, object)[] headers,
            object[][] data, int positionColum, int positionRow)
        {
            if (worksheet == null)
                throw new ArgumentNullException(nameof(worksheet));

            if (headers == null)
                throw new ArgumentNullException(nameof(headers));

            if (positionColum < 1)
                throw new ArgumentException(nameof(positionColum));

            if (positionRow < 1)
                throw new ArgumentException(nameof(positionRow));

            var table = worksheet.Cell(positionRow, positionColum).InsertTable(data);

            for (int i = 0; i < headers.Length; i++)
            {
                table.HeadersRow().Cell(i + 1).SetValue(headers[i].Item1);
                table.SetShowTotalsRow().TotalsRow().Cell(i + 1).SetValue(headers[i].Item2);
            }

            table.Theme = XLTableTheme.TableStyleMedium15;
        }
    }
}
