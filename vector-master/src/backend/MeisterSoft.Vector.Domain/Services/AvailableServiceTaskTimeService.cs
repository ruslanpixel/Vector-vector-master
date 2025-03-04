namespace MeisterSoft.Vector.Domain.Services
{
    //todo: переписать понятние
    public sealed class AvailableServiceTaskTimeService
    {
        public int GetAvailableServiceTaskTime(
            int schemeTimeInMinutes,
            int totalTimeByMarkTasksInMinutes,
            int totalTimeByServiceTasksInMinutes)
        {
            if (totalTimeByMarkTasksInMinutes == 0)
            {
                var value = schemeTimeInMinutes - totalTimeByServiceTasksInMinutes;

                if (value > DomainConsts.MaxPlannedMinutesForAllTasksInDay)
                    return DomainConsts.MaxPlannedMinutesForAllTasksInDay;

                if (value < 0)
                    return 0;

                return value;
            }

            if (totalTimeByServiceTasksInMinutes == 0)
            {
                var value = DomainConsts.MaxPlannedMinutesForAllTasksInDay - totalTimeByMarkTasksInMinutes;

                if (value > schemeTimeInMinutes)
                    return schemeTimeInMinutes;

                if (value < 0)
                    return 0;

                return value;
            }

            {
                var value = DomainConsts.MaxPlannedMinutesForAllTasksInDay -
                    (totalTimeByMarkTasksInMinutes + totalTimeByServiceTasksInMinutes);

                if (value > schemeTimeInMinutes)
                {
                    value = schemeTimeInMinutes;

                    if (value > DomainConsts.MaxPlannedMinutesForAllTasksInDay)
                        return DomainConsts.MaxPlannedMinutesForAllTasksInDay;
                }

                return value;
            }
        }
    }
}
