using MeisterSoft.Vector.Domain.Entities.Base;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Infrastructure.Commands
{
    public interface IUpdateCommand
    {
        Task ExecuteAsync<TEntity>(TEntity entity) where TEntity : Entity;
    }
}
