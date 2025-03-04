using MeisterSoft.Vector.TemplateTasksFileParsing.Dtos;
using MeisterSoft.Vector.TemplateTasksFileParsing.Exceptions;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MeisterSoft.Vector.TemplateTasksFileParsing
{
    public sealed class TemplateTasksFileParser
    {
        private const int NumberColumnIndex = 1;
        private const int TitleColumnIndex = 2;
        private const int CompletionPercentageColumnIndex = 3;
        private const int ManHoursColumnIndex = 4;

        private const string LineBreakSeparator = "\r\n";

        public IReadOnlyCollection<TemplateTasksItemDto> Parse(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            var templateTasksItemDtos = new List<TemplateTasksItemDto>();

            using (var excelPackage = new ExcelPackage(stream))
            {
                var worksheet = excelPackage
                    .Workbook
                    .Worksheets
                    .FirstOrDefault();

                var numberColumnCells = worksheet.Cells[1, NumberColumnIndex, ExcelPackage.MaxRows - 1, NumberColumnIndex];

                string firstCellText = numberColumnCells
                    .FirstOrDefault().Text;

                if (string.IsNullOrWhiteSpace(firstCellText))
                    throw new InvalidHeaderException(0, 0);

                var allNumberCells = numberColumnCells
                    .Where(cell => cell.Value != null)
                    .Skip(1) // skip header
                    .ToArray();

                if (allNumberCells.Length == 0)
                    return templateTasksItemDtos;

                foreach (ExcelRangeBase numberCell in allNumberCells)
                {
                    var mergeCellId = worksheet.GetMergeCellId(numberCell.Start.Row, numberCell.Start.Column);

                    bool isSingleLineRow = mergeCellId == 0;
                                    
                    RowDataAsStringsDto rowDataAsStringsDto = new RowDataAsStringsDto();

                    rowDataAsStringsDto.Number = numberCell?.Value?.ToString();

                    if (isSingleLineRow)
                    {
                        rowDataAsStringsDto.TitleLines = new string[]
                        {
                            worksheet.Cells[numberCell.Start.Row, TitleColumnIndex]?.Value?.ToString()
                        };

                        rowDataAsStringsDto.CompletionPercentage =
                            worksheet.Cells[numberCell.Start.Row, CompletionPercentageColumnIndex]?.Value?.ToString();

                        rowDataAsStringsDto.ManHours =
                            worksheet.Cells[numberCell.Start.Row, ManHoursColumnIndex]?.Value?.ToString();
                    }
                    else
                    {
                        var range = worksheet.MergedCells[mergeCellId];
                        var cellsByRange = worksheet.Cells[range];

                        var titleLinesCells = worksheet.Cells[cellsByRange.Start.Row, TitleColumnIndex,
                            cellsByRange.End.Row, TitleColumnIndex];
                        rowDataAsStringsDto.TitleLines = titleLinesCells
                            .Where(cell => cell.Value != null)
                            .Select(cell => cell.Value.ToString())
                            .ToArray();

                        var completionPercentageCells = worksheet.Cells[cellsByRange.Start.Row,
                            CompletionPercentageColumnIndex, cellsByRange.End.Row, CompletionPercentageColumnIndex];
                        rowDataAsStringsDto.CompletionPercentage = completionPercentageCells
                            .Where(cell => cell.Value != null)
                            .Select(cell => cell.Value.ToString())
                            .FirstOrDefault(p => p != null);

                        var manHoursCells = worksheet.Cells[cellsByRange.Start.Row, ManHoursColumnIndex,
                            cellsByRange.End.Row, ManHoursColumnIndex];
                        rowDataAsStringsDto.ManHours = manHoursCells
                            .Where(cell => cell.Value != null)
                            .Select(cell => cell.Value.ToString())
                            .FirstOrDefault(p => p != null);
                    }

                    TemplateTasksItemDto item = new TemplateTasksItemDto();

                    if (int.TryParse(rowDataAsStringsDto.Number.Trim(), out int number) == false)
                        throw new InvalidNumberException(numberCell.Start.Row, numberCell.Start.Column);
                    item.Number = number;

                    string title = string.Join(LineBreakSeparator, rowDataAsStringsDto.TitleLines);
                    if (string.IsNullOrWhiteSpace(title))
                        throw new EmptyTitleException(numberCell.Start.Row, numberCell.Start.Column);
                    item.Title = title;

                    if (string.IsNullOrWhiteSpace(rowDataAsStringsDto.CompletionPercentage))
                        throw new EmptyCompletionPercentageException(numberCell.Start.Row, numberCell.Start.Column);

                    if (decimal.TryParse(rowDataAsStringsDto.CompletionPercentage.Trim().Replace(',', '.'),
                        out decimal completionPercentage) == false)
                    {
                        throw new InvalidCompletionPercentageException(numberCell.Start.Row, numberCell.Start.Column);
                    }
                    item.CompletionPercentage = completionPercentage;

                    if (string.IsNullOrWhiteSpace(rowDataAsStringsDto.ManHours))
                        throw new EmptyManHoursException(numberCell.Start.Row, numberCell.Start.Column);
                    if (decimal.TryParse(rowDataAsStringsDto.ManHours.Trim().Replace(',', '.'),
                        out decimal manHours) == false)
                    {
                        throw new InvalidManHoursException(numberCell.Start.Row, numberCell.Start.Column);
                    }
                    item.ManHours = manHours;

                    templateTasksItemDtos.Add(item);
                }

                if (templateTasksItemDtos[0].Number != 1)
                    throw new NumberOrderNotStartedFromOneException();

                for (int i = 0; i < templateTasksItemDtos.Count; i++)
                {
                    int expectedNumber = i + 1;
                    if (templateTasksItemDtos[i].Number != expectedNumber)
                        throw new InvalidNumberOrderException(expectedNumber);
                }
            }

            return templateTasksItemDtos;
        }

        private class RowDataAsStringsDto
        {
            public string Number { get; set; }

            public string[] TitleLines { get; set; }

            public string CompletionPercentage { get; set; }

            public string ManHours { get; set; }
        }
    }
}
