using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Application.Infrastructure.Commands;

namespace MeisterSoft.Vector.Infrastructure.Commands
{
    public class UpdateCommand : IUpdateCommand
    {
        private readonly DefaultContext _context;

        public UpdateCommand(DefaultContext context)
        {
            _context = context;
        }

        public async Task ExecuteAsync<TEntity>(TEntity entity) where TEntity : Entity
        {
            _context.Set<TEntity>().Update(entity);

            await _context.SaveChangesAsync();
        }
    }
}
