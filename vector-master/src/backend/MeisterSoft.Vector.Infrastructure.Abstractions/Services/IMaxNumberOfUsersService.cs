using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Abstractions.Services
{
    public interface IMaxNumberOfUsersService
    {
        Task<int> GetMaxNumberOfUsers(bool shouldUpdateImmediately);
    }
}
