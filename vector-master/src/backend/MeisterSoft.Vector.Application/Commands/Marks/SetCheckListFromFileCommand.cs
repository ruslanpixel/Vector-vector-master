using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Mappers;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.CheckListFileParsing;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using Microsoft.AspNetCore.Http;

namespace MeisterSoft.Vector.Application.Commands.Marks
{
    public class SetCheckListFromFileCommand
    {
        private readonly CheckListFileParser _checkListFileParser;
        private readonly CheckListMapper _checkListMapper;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public SetCheckListFromFileCommand(
            CheckListFileParser checkListFileParser,
            CheckListMapper checkListMapper,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _checkListFileParser = checkListFileParser;
            _checkListMapper = checkListMapper;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task<CheckListModel> ExecuteAsync(Guid markId, IFormFile file)
        {
            //todo: проверять что ContentType == xls | xlsx и файл заканчивается на. и написать тесты

            //todo: добавить проверки на конкретные перм для РП

            Mark mark = await _getByIdQuery.ExecuteAsync<Mark>(markId, nameof(Mark.TemplateTasks));

            if (mark == null)
                throw new EntityNotFoundException<Mark>(markId);

            string[] checkListLines = null;
            using (var stream = file.OpenReadStream())
                checkListLines = _checkListFileParser.Parse(stream);

            var inspectorsOrder = new[] { CheckListRole.Teamleader, CheckListRole.ProjectManager };

            CheckList checkList = new CheckList
            {
                InspectorsOrder = inspectorsOrder,
                Items = checkListLines.Select(line => new CheckListItem
                {
                    Inspectors = inspectorsOrder.Select(o => false).ToArray(),
                    Name = line
                }).ToArray()
            };

            mark.SetCheckList(checkList);

            await _updateCommand.ExecuteAsync(mark);

            return _checkListMapper.Map(checkList);
        }
    }
}
