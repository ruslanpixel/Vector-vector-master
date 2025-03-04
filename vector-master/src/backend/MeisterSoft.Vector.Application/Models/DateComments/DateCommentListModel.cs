using System;

namespace MeisterSoft.Vector.Application.Models.DateComments
{
    public class DateCommentListModel
    {
        public Guid Id { get; set; }

        public string Text { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedById { get; set; }
    }
}
