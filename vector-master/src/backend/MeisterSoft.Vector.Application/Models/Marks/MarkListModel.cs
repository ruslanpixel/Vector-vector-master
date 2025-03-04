using MeisterSoft.Vector.Domain.Marks;
using System;

namespace MeisterSoft.Vector.Application.Models.Marks
{
    public class MarkListModel
    {
        public Guid Id { get; set; }

        public Guid FolderId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public MarkListModel()
        {

        }

        public MarkListModel(Mark mark)
        {
            Id = mark.Id;
            FolderId = mark.FolderId;
            Description = mark.Description;

            if (mark.IsPartMark())
                Title = mark.GetPartMarkTitle();
            else
                Title = mark.Title;
        }
    }
}
