using MeisterSoft.Vector.Domain.StageMarks;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public static class StageMarkStatusExtensions
    {
        public static string Translate(this StageMarkStatus stageMarkStatus)
        {
            switch (stageMarkStatus)
            {
                case StageMarkStatus.New:
                    return "Новая";
                case StageMarkStatus.InProgress:
                    return "В работе";
                case StageMarkStatus.Done:
                    return "Завершена";
                default:
                    return string.Empty;
            }
        }

        public static string GetHtmlColor(this StageMarkStatus stageMarkStatus)
        {
            switch (stageMarkStatus)
            {
                case StageMarkStatus.New:
                    return "#9EB419";
                case StageMarkStatus.InProgress:
                    return "#277AA9";
                case StageMarkStatus.Done:
                    return "#15AB24";
                default:
                    return "#FFFFFF";
            }
        }
    }
}
