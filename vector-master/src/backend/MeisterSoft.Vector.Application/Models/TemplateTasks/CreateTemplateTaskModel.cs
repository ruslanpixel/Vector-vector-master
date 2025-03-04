using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.TemplateTasks
{
    public class CreateTemplateTaskModel
    {
        [Required]
        public Guid? MarkId { get; set; }

        [Required]
        public string Name { get; set; }
        
        //todo: убрать после поддержки фронтом
        //[Required]
        public decimal? CompletionPercentage { get; set; }
        
        //todo: убрать после поддержки фронтом
        //[Required]
        public decimal? ManHours { get; set; }
    }
}
