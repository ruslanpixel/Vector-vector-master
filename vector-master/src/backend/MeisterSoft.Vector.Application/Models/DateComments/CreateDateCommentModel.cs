using System;

namespace MeisterSoft.Vector.Application.Models.DateComments
{
    public class CreateDateCommentModel
    {
        public Guid UserTaskId { get; set; }

        public DateTime Date { get; set; }

        public string Text { get; set; }
    }
}
