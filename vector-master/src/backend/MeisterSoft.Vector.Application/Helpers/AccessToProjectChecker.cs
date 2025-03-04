using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Helpers
{
    public sealed class AccessToProjectChecker
    {
        private readonly IProjectsRepository _projectsRepository;
        private readonly IStagesRepository _stagesRepository;
        private readonly IIncomesRepository _incomesRepository;
        private readonly IExpensesRepository _expensesRepository;
        private readonly ICurrentUserStorage _currentUserStorage;

        public AccessToProjectChecker(
            IProjectsRepository projectsRepository,
            IStagesRepository stagesRepository,
            IIncomesRepository incomesRepository,
            IExpensesRepository expensesRepository,
            ICurrentUserStorage currentUserStorage)
        {
            _projectsRepository = projectsRepository;
            _stagesRepository = stagesRepository;
            _incomesRepository = incomesRepository;
            _expensesRepository = expensesRepository;
            _currentUserStorage = currentUserStorage;
        }

        public async Task CheckAccessByProject(Guid projectId)
        {
            await CheckByProject(projectId);
        }

        public async Task CheckAccessByStage(Guid stageId)
        {
            Guid projectId = await _stagesRepository.GetProjectByStage(stageId);
            await CheckByProject(projectId);
        }

        public async Task CheckAccessByIncome(Guid incomeId)
        {
            Guid projectId = await _incomesRepository.GetProjectByIncome(incomeId);
            await CheckByProject(projectId);
        }

        public async Task CheckAccessByExpense(Guid expenseId)
        {
            Guid projectId = await _expensesRepository.GetProjectByExpense(expenseId);
            await CheckByProject(projectId);
        }

        private async Task CheckByProject(Guid projectId)
        {
            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            if (currentUser.HasPermission(Api.Permissions.Projects.Read) == false)
            {
                if (currentUser.HasPermission(Api.Permissions.Projects.ReadOnlyMine))
                {
                    var currentUserContainsInAllowedUsers =
                        await _projectsRepository.UserContainsInAllowedUsers(projectId, currentUser.Id);

                    if (currentUserContainsInAllowedUsers == false)
                        throw new ForbiddenException("You cannot read this project");
                }
                else
                    throw new ForbiddenException("You cannot read projects");
            }
        }

    }
}
