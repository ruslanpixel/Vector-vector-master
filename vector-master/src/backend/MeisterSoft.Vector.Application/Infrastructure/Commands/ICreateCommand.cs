using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Application.Infrastructure.Commands
{
    public interface ICreateCommand
    {
        Task ExecuteAsync<TEntity>(TEntity entity) where TEntity : Entity;
    }
}
