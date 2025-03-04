namespace MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data
{
    public class NameChangedTaskHistoryItemData : TaskHistoryItemData
    {
        public override TaskHistoryItemType Type => TaskHistoryItemType.NameChanged;

        public string OldName { get; set; }

        public string NewName { get; set; }

        public NameChangedTaskHistoryItemData()
        {

        }

        public NameChangedTaskHistoryItemData(string oldName, string newName)
        {
            OldName = oldName;
            NewName = newName;
        }
    }
}
