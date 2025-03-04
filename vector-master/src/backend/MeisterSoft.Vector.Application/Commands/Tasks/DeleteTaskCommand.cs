using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Commands.Tasks;

namespace MeisterSoft.Vector.Application.Commands
{
    public class DeleteTaskCommand
    {
        private readonly DeleteTaskInternalCommand _deleteTaskCommand;

        public DeleteTaskCommand(DeleteTaskInternalCommand deleteTaskCommand)
        {
            _deleteTaskCommand = deleteTaskCommand;
        }

        public async Task ExecuteAsync(Guid taskId)
        {
            await _deleteTaskCommand.ExecuteAsync(taskId);
        }
    }
}
