using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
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
    public class UpdateMarkCommand
    {
        private readonly UniqueAndExistEntitiesValidator _uniqueAndExistEntitiesValidator;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateMarkCommand;

        public UpdateMarkCommand(
            UniqueAndExistEntitiesValidator uniqueAndExistEntitiesValidator,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateMarkCommand)
        {
            _uniqueAndExistEntitiesValidator = uniqueAndExistEntitiesValidator;
            _getByIdQuery = getByIdQuery;
            _updateMarkCommand = updateMarkCommand;
        }

        public async Task ExecuteAsync(Guid markId, UpdateMarkModel updateMarkModel)
        {
            string title = updateMarkModel.Title;
            string description = updateMarkModel.Description;

            var teamIds = updateMarkModel.TeamIds.ToArray();

            await _uniqueAndExistEntitiesValidator.Validate<Team>(teamIds);

            Mark mark = await _getByIdQuery.ExecuteAsync<Mark>(markId,
                $"{nameof(Mark.MarkTeamRelations)}");

            if (mark == null)
                throw new EntityNotFoundException<Mark>(markId);

            ((IMark)mark).Update(
                title: title,
                description: description,
                teamIds: teamIds);

            await _updateMarkCommand.ExecuteAsync(mark);
        }
    }
}
