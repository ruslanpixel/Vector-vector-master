using OfficeOpenXml;
using System;
using System.IO;
using System.Linq;

namespace MeisterSoft.Vector.CheckListFileParsing
{
    public class CheckListFileParser
    {
        private const int expectedFirstNumber = 1;
        private const int NumberColumnIndex = 1;
        private const int TextColumnIndex = 2;
        private const int HeaderRowIndex = 1;

        public string[] Parse(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            using (var excelPackage = new ExcelPackage(stream))
            {
                var worksheet = excelPackage
                    .Workbook
                    .Worksheets
                    .FirstOrDefault();

                ValidateNumbers(worksheet);

                string[] lines = GetLines(worksheet);

                if (lines.All(line => line != null) == false)
                    throw new CheckListFileParseException("Invalid lines");

                return lines;
            }
        }

        private void ValidateNumbers(ExcelWorksheet worksheet)
        {
            string numberColumnHeaderText = worksheet.Cells[HeaderRowIndex, NumberColumnIndex].Text;
            string textColumnHeaderText = worksheet.Cells[HeaderRowIndex, TextColumnIndex].Text;

            // Is empty header
            if (numberColumnHeaderText == null || textColumnHeaderText == null)
                throw new CheckListFileParseException("Empty header");

            string[] numberStrings = worksheet
                .Cells[HeaderRowIndex, NumberColumnIndex, worksheet.Dimension.Rows, NumberColumnIndex]
                .Select(cell => cell.Text)
                .Skip(1)
                .ToArray();

            if (numberStrings.All(n => int.TryParse(n, out int _)) == false)
                throw new CheckListFileParseException("Invalid number order: Not a number");

            var numbers = numberStrings.Select(n => int.Parse(n)).ToArray();

            if (numbers.Count() == 0)
                throw new CheckListFileParseException("Invalid number order: empty list of numbers");

            if (numbers.First() != expectedFirstNumber)
                throw new CheckListFileParseException("Invalid number order: started from not '1'");

            for (int i = 0; i < numbers.Length; i++)
            {
                int expectedNumber = i + 1;

                if (numbers[i] != expectedNumber)
                    throw new CheckListFileParseException("Invalid number order: sweeped or skipped");
            }
        }

        private string[] GetLines(ExcelWorksheet worksheet)
        {
            return worksheet
                .Cells[1, TextColumnIndex, worksheet.Dimension.Rows, TextColumnIndex]
                .Select(cell => cell.Text)
                .Skip(1)
                .ToArray();
        }
    }
}
