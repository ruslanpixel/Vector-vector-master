using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class StageModel
    {
        public Guid Id { get; set; }

        public Guid ParentId { get; set; }

        public Guid ProjectId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        /// <summary>
        /// Затраты на рабочую группу
        /// </summary>
        public decimal? WorkingGroupCosts { get; set; }

        /// <summary>
        /// Командировочные расходы
        /// </summary>
        public decimal? TravelExpenses { get; set; }

        public decimal? Cost { get; set; }

        public bool IsSpecial { get; set; }

        /// <summary>
        /// Допустимые даты изменения диапозона выполнения этапа (изнутри)
        /// </summary>
        public DateRangeModel AvailableDateRange { get; set; }

        public StageModel()
        {

        }

        public StageModel(Stage stage)
        {
            Id = stage.Id;
            ParentId = stage.ParentId.GetValueOrDefault();
            Name = stage.Name;
            Description = stage.Description;
            ProjectId = stage.ProjectId;
            StartDate = stage.StartDate;
            EndDate = stage.EndDate;
            WorkingGroupCosts = stage.WorkingGroupCosts;
            TravelExpenses = stage.TravelExpenses;
            Cost = stage.Cost;
            IsSpecial = stage.IsSpecial;
            AvailableDateRange = null;
        }

        public StageModel(Stage stage, DateRangeModel availableDateRange) : this(stage)
        {
            AvailableDateRange = availableDateRange;
        }
    }
}
