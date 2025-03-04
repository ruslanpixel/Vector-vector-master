using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Domain.Entities.Base;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Commands
{
    public class CreateCommand : ICreateCommand
    {
        private readonly DefaultContext _context;

        public CreateCommand(DefaultContext context)
        {
            _context = context;
        }

        public async Task ExecuteAsync<TEntity>(TEntity entity) where TEntity : Entity
        {
            _context.Set<TEntity>().Add(entity);

            await _context.SaveChangesAsync();
        }
    }
}
