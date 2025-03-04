using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.StageMarks
{
    public sealed class SetStageMarkStatusCommand
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly StageMarksService _stageMarksService;
        private readonly IUpdateCommand _updateCommand;

        public SetStageMarkStatusCommand(
            ICurrentUserStorage currentUserStorage,
            IGetByIdQuery getByIdQuery,
            StageMarksService stageMarksService,
            IUpdateCommand updateCommand)
        {
            _currentUserStorage = currentUserStorage;
            _getByIdQuery = getByIdQuery;
            _stageMarksService = stageMarksService;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid stageMarkId, SetStageMarkStatusModel setStageMarkStatusModel)
        {
            var newStageMarkStatus = setStageMarkStatusModel.NewStageMarkStatus;

            var stageMark = await _getByIdQuery.ExecuteAsync<StageMark>(stageMarkId);
            if (stageMark == null || stageMark.IsDeleted)
                throw new EntityNotFoundException<StageMark>(stageMarkId);

            StageMarkValidTransmissionsKey stageMarkValidTransmissionsKey
                = await ResolveStageMarkValidTransmissionsKey();

            _stageMarksService.SetStageMarkStatus(stageMark, newStageMarkStatus, stageMarkValidTransmissionsKey);

            await _updateCommand.ExecuteAsync(stageMark);
        }

        private async Task<StageMarkValidTransmissionsKey> ResolveStageMarkValidTransmissionsKey()
        {
            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            if (currentUser.HasPermission(Api.Permissions.StageMarkStatus.ProjectManagerFlow))
                return StageMarkValidTransmissionsKey.ProjectManagerFlow;

            if (currentUser.HasPermission(Api.Permissions.StageMarkStatus.TeamLeaderFlow))
                return StageMarkValidTransmissionsKey.TeamleaderFlow;
       
            throw new ForbiddenException("You cannot perform this action");
        }
    }
}
