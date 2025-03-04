using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Mappers;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;

namespace MeisterSoft.Vector.Application.Commands.Marks
{
    public class SetCheckListToMarkCommand
    {
        private const int expectedInspectorCount = 2;

        private readonly IGetByIdQuery _getByIdQuery;
        private readonly CheckListMapper _checkListMapper;
        private readonly IUpdateCommand _updateCommand;

        public SetCheckListToMarkCommand(
            IGetByIdQuery getByIdQuery,
            CheckListMapper checkListMapper,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _checkListMapper = checkListMapper;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid markId, CheckListModel checkListModel)
        {
            Validate(checkListModel);

            //todo: добавить проверки на конкретные перм для РП

            var mark = await _getByIdQuery.ExecuteAsync<Mark>(markId);

            if (mark == null)
                throw new EntityNotFoundException<Mark>(markId);

            CheckList checkList = _checkListMapper.Map(checkListModel);

            mark.SetCheckList(checkList);

            await _updateCommand.ExecuteAsync(mark);
        }

        private static void Validate(CheckListModel checkListModel)
        {
            if (checkListModel == null)
                throw new BadRequestException("Items must be set");

            if (checkListModel.InspectorOrder.Count() != expectedInspectorCount)
                throw new BadRequestException($"Inspector counts must be {expectedInspectorCount}");

            if (checkListModel.InspectorOrder.Contains(CheckListRole.Teamleader) == false)
                throw new BadRequestException($"Inspector with role {CheckListRole.Teamleader} must be contains");

            if (checkListModel.InspectorOrder.Contains(CheckListRole.ProjectManager) == false)
                throw new BadRequestException($"Inspector with role {CheckListRole.ProjectManager} must be contains");

            int firstInspectorCount = checkListModel.Items.FirstOrDefault()?.Inspectors.Count() ?? 0;
            foreach (var item in checkListModel.Items)
            {
                if (firstInspectorCount != item.Inspectors.Count())
                    throw new BadRequestException("Inspectors count not equals on different items");
            }
        }
    }
}
