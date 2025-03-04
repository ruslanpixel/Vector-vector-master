using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Commands.Tasks;

namespace MeisterSoft.Vector.Application.Commands.ServiceTasks
{
    public class DeleteServiceTaskCommand
    {
        private readonly DeleteTaskInternalCommand _deleteTaskCommand;

        public DeleteServiceTaskCommand(DeleteTaskInternalCommand deleteTaskCommand)
        {
            _deleteTaskCommand = deleteTaskCommand;
        }

        public async Task ExecuteAsync(Guid taskId)
        {
            await _deleteTaskCommand.ExecuteAsync(taskId);
        }
    }
}
