using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.TemplateTasks
{
    public class UpdateTemplateTaskModel
    {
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
