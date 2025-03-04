namespace MeisterSoft.Vector.Domain.Entities.Base
{
    // todo: добавить сюда [JsonConverter(typeof(StringEnumConverter))]
    public enum UserTaskStatus
    {
        New = 1,
        InProgress,
        Paused,
        Done,
        InReview,
        Decline
    }
}
