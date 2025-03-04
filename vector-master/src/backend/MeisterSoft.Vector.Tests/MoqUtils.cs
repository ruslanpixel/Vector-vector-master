using MockQueryable.Moq;
using System.Linq;

namespace MeisterSoft.Vector.Tests
{
    public static class MoqUtils
    {
        public static IQueryable<T> GetMockedQueryable<T>(params T[] models) where T : class
        {
            return models.AsQueryable().BuildMock().Object;
        }
    }
}
