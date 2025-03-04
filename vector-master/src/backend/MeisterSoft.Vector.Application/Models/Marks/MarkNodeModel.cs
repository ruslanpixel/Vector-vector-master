using System;
using System.Linq;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Marks;

namespace MeisterSoft.Vector.Application.Models.Marks
{
    public class MarkNodeModel
    {
        public Guid Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public int StageMarksCount { get; set; }

        public int TemplateTasksCount { get; set; }

        public PartMarkNodeModel[] Parts { get; set; }

        public MarkNodeModel()
        {

        }

        public MarkNodeModel(Mark mark)
        {
            Id = mark.Id;
            Title = mark.Title;
            Description = mark.Description;

            StageMarksCount = mark.StageMarks
                .Where(stageMark => !stageMark.IsDeleted)
                .Count();

            TemplateTasksCount = mark.TemplateTasks
                .Where(stageMark => !stageMark.IsDeleted)
                .Count();

            Parts = mark.PartMarks
                .Where(partMark => !partMark.IsDeleted)
                .OrderBy(partMark => partMark.Index)
                .Select(partMark => new PartMarkNodeModel(
                    partMark: partMark,
                    parentMarkTitle: mark.Title,
                    parentMarkDescription: mark.Description))
                .ToArray();
        }
    }
}
