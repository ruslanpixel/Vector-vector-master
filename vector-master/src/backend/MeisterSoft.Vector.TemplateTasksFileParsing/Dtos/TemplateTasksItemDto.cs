namespace MeisterSoft.Vector.TemplateTasksFileParsing.Dtos
{
    public sealed class TemplateTasksItemDto
    {
        public int Number { get; set; }

        public string Title { get; set; }

        public decimal CompletionPercentage { get; set; }

        public decimal ManHours { get; set; }
    }
}
