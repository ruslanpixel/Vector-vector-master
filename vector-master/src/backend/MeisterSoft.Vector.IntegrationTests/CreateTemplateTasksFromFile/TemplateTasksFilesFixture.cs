using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using System;

namespace MeisterSoft.Vector.IntegrationTests.CreateTemplateTasksFromFile
{
    //todo: сделать lazy
    public class TemplateTasksFilesFixture
    {
        private const string NormalFileName = "Normal.xlsx";
        private const string NormalEmptyFileName = "Normal.Empty.xlsx";
        private const string NormalCompletionPercentageHasCommaFileName = "Normal.CompletionPercentageHasComma.xlsx";
        private const string NormalManHoursHasCommaFileName = "Normal.ManHoursHasComma.xlsx";
        private const string NormalForTestOrderingFileName = "Normal.ForTestOrdering.xlsx";
        private const string InvalidEmptySinglelineRowFileName = "Invalid.EmptySinglelineRow.xlsx";
        private const string InvalidEmptyMultilineRowFileName = "Invalid.EmptyMultilineRow.xlsx";
        private const string InvalidEmptySinglelineTitleFileName = "Invalid.EmptySinglelineTitle.xlsx";
        private const string InvalidEmptyMultilineTitleFileName = "Invalid.EmptyMultilineTitle.xlsx";
        private const string InvalidEmptyNumberFileName = "Invalid.EmptyNumber.xlsx";
        private const string InvalidInvalidNumberFileName = "Invalid.InvalidNumber.xlsx";
        private const string InvalidEmptyManHoursFileName = "Invalid.EmptyManHours.xlsx";
        private const string InvalidInvalidManHoursFileName = "Invalid.InvalidManHours.xlsx";
        private const string InvalidEmptyCompletionPercentageFileName = "Invalid.EmptyCompletionPercentage.xlsx";
        private const string InvalidInvalidCompletionPercentageFileName = "Invalid.InvalidCompletionPercentage.xlsx";
        private const string InvalidInvalidNumberOrderStartFromNotOneFileName = "Invalid.InvalidNumberOrder.StartFromNotOne.xlsx";
        private const string InvalidInvalidNumberOrderNumberSkippedFileName = "Invalid.InvalidNumberOrder.NumberSkipped.xlsx";
        private const string InvalidInvalidNumberOrderNumbersSwappedFileName = "Invalid.InvalidNumberOrder.NumbersSwapped.xlsx";
        private const string EmptyHeaderFileName = "Invalid.EmptyHeader.xlsx";
        private const string NormalStrangeFileName = "Книга1.xlsx";

        public TestFileData Normal { get; }
        public TestFileData NormalEmpty { get; }
        public TestFileData NormalCompletionPercentageHasComma { get; }
        public TestFileData NormalManHoursHasComma { get; }
        public TestFileData InvalidEmptySinglelineRow { get; }
        public TestFileData InvalidEmptyMultilineRow { get; }
        public TestFileData InvalidEmptySinglelineTitle { get; }
        public TestFileData InvalidEmptyMultilineTitle { get; }
        public TestFileData InvalidEmptyNumber { get; }
        public TestFileData InvalidInvalidNumber { get; }
        public TestFileData InvalidEmptyManHours { get; }
        public TestFileData InvalidInvalidManHours { get; }
        public TestFileData InvalidEmptyCompletionPercentage { get; }
        public TestFileData InvalidInvalidCompletionPercentage { get; }
        public TestFileData InvalidInvalidNumberOrderStartFromNotOne { get; }
        public TestFileData InvalidInvalidNumberOrderNumberSkipped { get; }
        public TestFileData InvalidInvalidNumberOrderNumbersSwapped { get; }
        public TestFileData NormalForTestOrdering { get; }
        public TestFileData EmptyHeader { get; }
        public TestFileData NormalStrange { get; }

        public TemplateTasksFilesFixture()
        {
            Normal = new TestFileData(NormalFileName);
            NormalEmpty = new TestFileData(NormalEmptyFileName);
            NormalCompletionPercentageHasComma = new TestFileData(NormalCompletionPercentageHasCommaFileName);
            NormalManHoursHasComma = new TestFileData(NormalManHoursHasCommaFileName);
            NormalForTestOrdering = new TestFileData(NormalForTestOrderingFileName);
            InvalidEmptySinglelineRow = new TestFileData(InvalidEmptySinglelineRowFileName);
            InvalidEmptyMultilineRow = new TestFileData(InvalidEmptyMultilineRowFileName);
            InvalidEmptySinglelineTitle = new TestFileData(InvalidEmptySinglelineTitleFileName);
            InvalidEmptyMultilineTitle = new TestFileData(InvalidEmptyMultilineTitleFileName);
            InvalidEmptyNumber = new TestFileData(InvalidEmptyNumberFileName);
            InvalidInvalidNumber = new TestFileData(InvalidInvalidNumberFileName);
            InvalidEmptyManHours = new TestFileData(InvalidEmptyManHoursFileName);
            InvalidInvalidManHours = new TestFileData(InvalidInvalidManHoursFileName);
            InvalidEmptyCompletionPercentage = new TestFileData(InvalidEmptyCompletionPercentageFileName);
            InvalidInvalidCompletionPercentage = new TestFileData(InvalidInvalidCompletionPercentageFileName);
            InvalidInvalidNumberOrderStartFromNotOne = new TestFileData(InvalidInvalidNumberOrderStartFromNotOneFileName);
            InvalidInvalidNumberOrderNumberSkipped = new TestFileData(InvalidInvalidNumberOrderNumberSkippedFileName);
            InvalidInvalidNumberOrderNumbersSwapped = new TestFileData(InvalidInvalidNumberOrderNumbersSwappedFileName);
            EmptyHeader = new TestFileData(EmptyHeaderFileName);
            NormalStrange = new TestFileData(NormalStrangeFileName);
        }
    }
}
