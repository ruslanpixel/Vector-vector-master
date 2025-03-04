using System;
using System.Linq;
using System.Reflection;

namespace MeisterSoft.Vector.Domain.Marks
{
    [Obfuscation(Exclude = true)]
    public class CheckList
    {
        public CheckListRole[] InspectorsOrder { get; set; }

        public CheckListItem[] Items { get; set; }

        public int GetIndexByRole(CheckListRole role)
        {
            return Array.IndexOf(InspectorsOrder, role);
        }

        public bool ItemIndexInRange(int index)
        {
            return index >= 0 && index <= Items.Length - 1;
        }

        public static CheckList GetDefault()
        {
            return new CheckList
            {
                InspectorsOrder = new CheckListRole[]
                {
                    CheckListRole.Teamleader,
                    CheckListRole.ProjectManager
                },
                Items = new CheckListItem[0]
            };
        }

        public bool IsLast(CheckListRole checkListRole)
        {
            int checkingRoleIndex = GetIndexByRole(checkListRole);

            return checkingRoleIndex == InspectorsOrder.Length - 1;
        }

        public bool MayBeSet(int itemIndex, CheckListRole currentCheckingRole)
        {
            int checkingRoleIndex = GetIndexByRole(currentCheckingRole);

            return Items[itemIndex].Inspectors[checkingRoleIndex];
        }

        public CheckListRole GetFirstCheckingRole()
        {
            return InspectorsOrder.First();
        }
    }
}
