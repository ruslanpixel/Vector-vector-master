using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.DateComments;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.DateComments
{
    public sealed class CreateDateCommentCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public CreateDateCommentCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task<DateCommentModel> ExecuteAsync(CreateDateCommentModel createDateCommentModel)
        {
            var userTaskId = createDateCommentModel.UserTaskId;
            var date = createDateCommentModel.Date;
            var text = createDateCommentModel.Text;

            var userTask = await _getByIdQuery.ExecuteAsync<UserTask>(userTaskId,
                $"{nameof(UserTask.UserTaskRelations)}.{nameof(UserTaskRelation.Comments)}");

            if (userTask == null || userTask.IsDeleted)
                throw new EntityNotFoundException<UserTask>(userTaskId);

            var comment = userTask.AddComment(
                date: date,
                createdForId: userTask.UserId,
                text: text,
                taskId: userTask.TaskId);

            await _updateCommand.ExecuteAsync(userTask);

            return new DateCommentModel
            {
                Id = comment.Id,
                Text = comment.Text,
                Date = date,
                CreatedDate = comment.CreatedDate ?? default,
                CreatedById = comment.CreatedById,
                TaskId = userTask.TaskId,
                UserId = userTask.UserId,
                UserTaskId = userTaskId
            };
        }
    }
}
