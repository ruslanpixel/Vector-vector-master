using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Application.Models.Marks
{
    public class PartMarkNodeModel
    {
        public Guid Id { get; set; }

        public int Index { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int StageMarksCount { get; set; }

        public int TemplateTasksCount { get; set; }

        public PartMarkNodeModel()
        {

        }

        public PartMarkNodeModel(Mark partMark, string parentMarkTitle, string parentMarkDescription)
        {
            Id = partMark.Id;
            Index = partMark.Index;

            Name = PartMarkTitleBuilder.Build(parentMarkTitle, partMark.Index);

            Description = parentMarkDescription;

            StageMarksCount = partMark.StageMarks
                .Where(stageMark => !stageMark.IsDeleted)
                .Count();

            TemplateTasksCount = partMark.TemplateTasks
                .Where(stageMark => !stageMark.IsDeleted)
                .Count();
        }
    }
}
