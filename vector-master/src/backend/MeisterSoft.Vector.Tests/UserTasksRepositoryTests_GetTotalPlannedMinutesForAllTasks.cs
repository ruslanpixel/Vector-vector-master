using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Infrastructure.Repositories;
using Moq;

namespace MeisterSoft.Vector.Tests
{
    //todo: добавить тесты
    public class UserTasksRepositoryTests_GetTotalPlannedMinutesForAllTasks
    {
        private readonly Mock<IGetQueryableQuery> getQueryableQueryMock;

        private readonly UserTasksRepository userTasksRepository;

        public UserTasksRepositoryTests_GetTotalPlannedMinutesForAllTasks()
        {
            getQueryableQueryMock = new Mock<IGetQueryableQuery>();

            userTasksRepository = new UserTasksRepository(getQueryableQueryMock.Object);
        }

        // Пользователь не списывл время _ Его в результате нет
        // Пользователь списывал _ В результае есть
        // По нескольким задачам в один день _ Время суммируется
        // Польз списал вне периода _ в результате нет этой даты
        // 3 Пользователь списал в периоде _дата в результате есть (L, R, C)
        // Списать по нескольким датам в периоде _ по каждой дате время правильное
    }
}
