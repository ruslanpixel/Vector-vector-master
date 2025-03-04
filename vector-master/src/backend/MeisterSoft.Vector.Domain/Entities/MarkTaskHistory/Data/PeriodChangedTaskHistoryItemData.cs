namespace MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data
{
    public class PeriodChangedTaskHistoryItemData : TaskHistoryItemData
    {
        public override TaskHistoryItemType Type => TaskHistoryItemType.PeriodChanged;

        public Period OldPeriod { get; set; }

        public Period NewPeriod { get; set; }

        public PeriodChangedTaskHistoryItemData()
        {

        }

        public PeriodChangedTaskHistoryItemData(Period oldPeriod, Period newPeriod)
        {
            OldPeriod = oldPeriod;
            NewPeriod = newPeriod;
        }
    }
}
