using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.Domain.Dtos;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Newtonsoft.Json.Linq;

namespace MeisterSoft.Vector.Application.Commands.Projects
{
    public class ChangeStagesTreeParentsCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public ChangeStagesTreeParentsCommand(
            AccessToProjectChecker accessToProjectChecker,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(ChangeStagesTreeParentsModel changeTreeParentsModel)
        {
            Guid projectId = changeTreeParentsModel.ProjectId.Value;
            JToken tree = changeTreeParentsModel.Tree;
            ParentMoveModel[] parentMovesModels = changeTreeParentsModel.ParentMoves;

            ValidateParentMoving(parentMovesModels);

            var project = await _getByIdQuery.ExecuteAsync<Project>(projectId,
                $"{nameof(Project.Stages)}");

            if (project == null)
                throw new EntityNotFoundException<Project>(projectId);

            await _accessToProjectChecker.CheckAccessByProject(projectId);

            project.ChangeStagesTreeAndParents(tree, Map(parentMovesModels));

            await _updateCommand.ExecuteAsync(project);
        }

        private void ValidateParentMoving(ParentMoveModel[] parentMoving)
        {
            foreach (var parentMove in parentMoving)
            {
                if (parentMove.OldParentStageId == null && parentMove.NewParentStageId == null)
                {
                    throw new BadRequestException($"At least one id must be set in " +
                        $"{nameof(ChangeStagesTreeParentsModel.ParentMoves)}");
                }
            }
        }

        private ParentMove[] Map(ParentMoveModel[] parentMovesModels)
        {
            var result = new List<ParentMove>();

            foreach (var parentMovesModel in parentMovesModels)
            {
                if (parentMovesModel.NewParentStageId == null)
                {
                    result.Add(new ToRootParentMove(
                        stageId: parentMovesModel.StageId.Value,
                        oldParentStageId: parentMovesModel.OldParentStageId.Value));
                    continue;
                }

                if (parentMovesModel.OldParentStageId == null)
                {
                    result.Add(new FromRootParentMove(
                        stageId: parentMovesModel.StageId.Value,
                        newParentStageId: parentMovesModel.NewParentStageId.Value));
                    continue;
                }

                result.Add(new FromToParentMove(
                        stageId: parentMovesModel.StageId.Value,
                        oldParentStageId: parentMovesModel.OldParentStageId.Value,
                        newParentStageId: parentMovesModel.NewParentStageId.Value));
            }

            return result.ToArray();
        }
    }
}
