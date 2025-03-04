using System;

namespace MeisterSoft.Vector.Application.Models.DateComments
{
    public class DateCommentModel
    {
        public Guid Id { get; set; }

        public Guid TaskId { get; set; }

        public Guid UserTaskId { get; set; }

        public Guid UserId { get; set; }

        public DateTime Date { get; set; }

        public string Text { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedById { get; set; }
    }
}
