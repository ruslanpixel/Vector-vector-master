using System;
using System.Linq;
using System.Reflection;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Marks;

namespace MeisterSoft.Vector.Application.Models.Marks
{
    [Obfuscation(Exclude = true)]
    public class MarkModel
    {
        public Guid Id { get; set; }

        public Guid FolderId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public Guid[] TeamIds { get; set; }

        public CheckListModel CheckList { get; set; }

        public TemplateTaskModel[] TemplateTasks { get; set; }

        public Guid[] TemplateTasksOrder { get; set; }

        public bool IsPartMark { get; set; }

        public MarkModel()
        {

        }

        public MarkModel(Mark mark, CheckListModel checkList)
        {
            Id = mark.Id;
            FolderId = mark.FolderId;
            Description = mark.Description;

            //todo: переделать
            if (mark.IsPartMark())
            {
                Title = mark.GetPartMarkTitle();

                TeamIds = mark.ParentMark.MarkTeamRelations
                    .Where(mtr => mtr.IsDeleted == false)
                    .Select(mtr => mtr.TeamId)
                    .ToArray();
            }
            else
            {
                Title = mark.Title;

                TeamIds = mark.MarkTeamRelations
                   .Where(mtr => mtr.IsDeleted == false)
                   .Select(mtr => mtr.TeamId)
                   .ToArray();
            }

            CheckList = checkList;

            TemplateTasks = mark.TemplateTasks
                .Where(templateTask => templateTask.IsDeleted == false)
                .Select(templateTask => new TemplateTaskModel(templateTask))
                .ToArray();

            TemplateTasksOrder = mark.TemplateTasksOrder?.ToArray();

            IsPartMark = mark.IsPartMark();
        }
    }
}
