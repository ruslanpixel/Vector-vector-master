namespace MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data
{
    public class DescriptionChangedTaskHistoryItemData : TaskHistoryItemData
    {
        public override TaskHistoryItemType Type => TaskHistoryItemType.DescriptionChanged;

        public string OldDescription { get; set; }

        public string NewDescription { get; set; }

        public DescriptionChangedTaskHistoryItemData()
        {

        }

        public DescriptionChangedTaskHistoryItemData(string oldDescription, string newDescription)
        {
            OldDescription = oldDescription;
            NewDescription = newDescription;
        }
    }
}
