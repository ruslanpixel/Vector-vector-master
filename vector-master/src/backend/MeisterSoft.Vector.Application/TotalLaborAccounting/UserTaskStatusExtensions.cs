using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Application.TotalLaborAccounting
{
    public static class UserTaskStatusExtensions
    {
        public static string Translate(this UserTaskStatus userTaskStatus)
        {
            switch (userTaskStatus)
            {
                case UserTaskStatus.New: 
                    return "Новая";
                case UserTaskStatus.InProgress: 
                    return "В работе";
                case UserTaskStatus.Paused: 
                    return "Приостановлена";
                case UserTaskStatus.InReview:
                    return "На проверке";
                case UserTaskStatus.Decline:
                    return "Отклонена";
                case UserTaskStatus.Done: 
                    return "Завершена";
                default: 
                    return string.Empty;
            }
        }

        public static string GetHtmlColor(this UserTaskStatus userTaskStatus)
        {
            switch (userTaskStatus)
            {
                case UserTaskStatus.New:
                    return "#9EB419";
                case UserTaskStatus.InProgress:
                    return "#277AA9";
                case UserTaskStatus.Paused:
                    return "#525252";
                case UserTaskStatus.InReview:
                    return "#F18C2E";
                case UserTaskStatus.Decline:
                    return "#B11F88";
                case UserTaskStatus.Done:
                    return "#15AB24";
                default:
                    return "#FFFFFF";
            }
        }
    }
}
