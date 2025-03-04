using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Application.Mappers
{
    public class CheckListMapper
    {
        public CheckList Map(CheckListModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            return new CheckList
            {
                InspectorsOrder = model.InspectorOrder.ToArray(),
                Items = model.Items.Select(item => new CheckListItem
                {
                    Name = item.Name,
                    Inspectors = item.Inspectors.ToArray()
                }).ToArray()
            };
        }

        public CheckListModel Map(CheckList checkList)
        {
            if (checkList == null)
                return GetDefault();

            return new CheckListModel
            {
                InspectorOrder = checkList.InspectorsOrder.ToArray(),
                Items = checkList.Items.Select(item => new CheckListItemModel
                {
                    Name = item.Name,
                    Inspectors = item.Inspectors.ToArray()
                }).ToArray()
            };
        }

        private CheckListModel GetDefault()
        {
            return new CheckListModel
            {
                InspectorOrder = new CheckListRole[]
                    {
                        CheckListRole.Teamleader,
                        CheckListRole.ProjectManager,
                    },
                Items = new CheckListItemModel[0]
            };
        }
    }
}
