using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Validators;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.StageMarks
{
    public class UpdateStageMarkCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly UniqueAndExistEntitiesValidator _uniqueAndExistEntitiesValidator;

        public UpdateStageMarkCommand(IGetByIdQuery getByIdQuery, IUpdateCommand updateCommand,
            UniqueAndExistEntitiesValidator uniqueAndExistEntitiesValidator)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
            _uniqueAndExistEntitiesValidator = uniqueAndExistEntitiesValidator;
        }

        public async Task ExecuteAsync(Guid stageMarkId, UpdateStageMaskModel updateStageMarkModel)
        {
            DateTime startDate = updateStageMarkModel.DateRange.Start.Value;
            DateTime endDate = updateStageMarkModel.DateRange.End.Value;

            var desciption = updateStageMarkModel.Description;

            var documentIds = updateStageMarkModel.Documents
                .Select(document => document.Id.Value)
                .ToArray();
            var teamIds = updateStageMarkModel.TeamIds;

            await _uniqueAndExistEntitiesValidator.Validate<Document>(documentIds);
            await _uniqueAndExistEntitiesValidator.Validate<Team>(teamIds);

            var stageMark = await _getByIdQuery.ExecuteAsync<StageMark>(stageMarkId,
                $"{nameof(StageMark.StageMarkTeamRelations)}",
                $"{nameof(StageMark.StageMarkDocumentRelations)}",
                $"{nameof(StageMark.StageTasks)}",
                $"{nameof(StageMark.Stage)}");

            if (stageMark == null)
                throw new EntityNotFoundException<StageMark>(stageMarkId);

            var period = new Period(startDate, endDate);

            stageMark.SetPeriod(period);
            stageMark.SetDescription(desciption);
            stageMark.UpdateTeams(teamIds);
            stageMark.UpdateDocuments(documentIds);

            await _updateCommand.ExecuteAsync(stageMark);
        }
    }
}
