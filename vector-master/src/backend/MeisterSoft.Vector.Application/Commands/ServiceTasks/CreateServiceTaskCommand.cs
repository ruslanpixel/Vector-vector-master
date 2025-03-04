using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Models.ServiceTasks;

namespace MeisterSoft.Vector.Application.Commands.ServiceTasks
{
    public class CreateServiceTaskCommand
    {
        private readonly ICreateCommand _createCommand;

        public CreateServiceTaskCommand(ICreateCommand createCommand)
        {
            _createCommand = createCommand;
        }

        public async Task<ServiceTaskGetModel> ExecuteAsync(ServiceTaskPostModel serviceTaskModel)
        {
            StageTask serviceTask = new StageTask
            {
                Name = serviceTaskModel.Name,
                ShortName = serviceTaskModel.ShortName,
                Description = serviceTaskModel.Description
            };

            await _createCommand.ExecuteAsync(serviceTask);

            return new ServiceTaskGetModel(serviceTask);
        }
    }
}
