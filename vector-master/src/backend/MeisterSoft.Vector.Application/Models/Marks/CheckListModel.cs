using MeisterSoft.Vector.Domain.Marks;
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.Marks
{
    [Obfuscation(Exclude = true)]
    public class CheckListModel : IEquatable<CheckListModel>
    {
        [Required]
        public CheckListRole[] InspectorOrder { get; set; }

        [Required]
        public CheckListItemModel[] Items { get; set; }

        public bool Equals(CheckListModel other)
        {
            if (InspectorOrder.Length != other.InspectorOrder.Length)
                return false;

            for (int i = 0; i < InspectorOrder.Length; i++)
            {
                if (InspectorOrder[i] != other.InspectorOrder[i])
                    return false;
            }

            if (Items.Length != other.Items.Length)
                return false;

            for (int i = 0; i < Items.Length; i++)
            {
                if (Items[i].Name != other.Items[i].Name)
                    return false;

                if (Items[i].Inspectors.Length != other.Items[i].Inspectors.Length)
                    return false;

                for (int j = 0; j < Items[i].Inspectors.Length; j++)
                {
                    if (Items[i].Inspectors[j] != other.Items[i].Inspectors[j])
                        return false;
                }
            }

            return true;
        }
    }
}
