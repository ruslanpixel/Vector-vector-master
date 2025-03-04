using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Mappers;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Validators;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Marks
{
    public class CreateMarkCommand
    {
        private readonly CheckListMapper _checkListMapper;
        private readonly UniqueAndExistEntitiesValidator _uniqueAndExistEntitiesValidator;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public CreateMarkCommand(
            CheckListMapper checkListMapper,
            UniqueAndExistEntitiesValidator uniqueAndExistEntitiesValidator,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _checkListMapper = checkListMapper;
            _uniqueAndExistEntitiesValidator = uniqueAndExistEntitiesValidator;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task<MarkModel> ExecuteAsync(CreateMarkModel createMarkModel)
        {
            string title = createMarkModel.Title;
            string description = createMarkModel.Description;
            Guid folderId = createMarkModel.FolderId.Value;

            var teamIds = createMarkModel.TeamIds.ToArray();

            await _uniqueAndExistEntitiesValidator.Validate<Team>(teamIds);

            Folder folder = await _getByIdQuery.ExecuteAsync<Folder>(folderId,
                $"{nameof(Folder.Children)}",
                $"{nameof(Folder.Marks)}");

            if (folder == null)
                throw new EntityNotFoundException<Folder>(folderId);

            var mark = new Mark(
                folder: folder,
                title: title,
                description: description,
                teamIds: teamIds);

            folder.AddMark(mark);

            await _updateCommand.ExecuteAsync(folder);

            var checkListModel = _checkListMapper.Map(mark.CheckList);

            return new MarkModel(mark, checkListModel);
        }
    }
}
