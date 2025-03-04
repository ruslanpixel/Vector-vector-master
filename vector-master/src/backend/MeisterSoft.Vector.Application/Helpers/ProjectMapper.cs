using System;
using System.Linq;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Projects;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Helpers
{
    public class ProjectMapper
    {
        private readonly IGetRootStageByProjectQuery _getRootStageByProject;
        private readonly IGetUserByIdQuery _getUserById;

        public ProjectMapper(
            IGetRootStageByProjectQuery getRootStageByProject,
            IGetUserByIdQuery getUserById)
        {
            _getRootStageByProject = getRootStageByProject;
            _getUserById = getUserById;
        }

        public async Task<ShortProjectModel> MapToShort(Project project)
        {
            //todo: использовать другой
            Stage rootStage = await _getRootStageByProject.ExecuteAsync(project.Id);

            decimal incomeValue = 0;
            if (rootStage != null)
            {
                StageIncome income = rootStage.Incomes.FirstOrDefault();

                if (income != null)
                    incomeValue = income.Amount;
            }

            return new ShortProjectModel(project, incomeValue);
        }
    }
}
