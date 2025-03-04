using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.Iterations;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Application.Commands.Iterations
{
    public class SetCheckListItemCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IUpdateCommand _updateCommand;

        public SetCheckListItemCommand(
            IGetByIdQuery getByIdQuery,
            ICurrentUserStorage currentUserStorage,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _currentUserStorage = currentUserStorage;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid iterationId, SetCheckListItemModel setCheckListItemModel)
        {
            int index = setCheckListItemModel.Index.Value;
            bool value = setCheckListItemModel.Value.Value;

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();
            var domainUser = currentUser.ToDomainUser();

            var iteration = await _getByIdQuery.ExecuteAsync<Iteration>(iterationId);

            if (iteration == null)
                throw new EntityNotFoundException<Iteration>(iterationId);

            iteration.SetCheckListItem(domainUser, index, value);

            await _updateCommand.ExecuteAsync(iteration);
        }
    }
}
