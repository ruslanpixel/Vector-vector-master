using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models
{
    public class UpdateStageModel
    {
        [Required]
        [MaxLength(256)]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime? StartDate { get; set; }

        [Required]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Затраты на рабочую группу
        /// </summary>
        public decimal? WorkingGroupCosts { get; set; }

        /// <summary>
        /// Командировочные расходы
        /// </summary>
        public decimal? TravelExpenses { get; set; }

        public decimal? Cost { get; set; }

        [Required]
        public bool? IsSpecial { get; set; }
    }
}
