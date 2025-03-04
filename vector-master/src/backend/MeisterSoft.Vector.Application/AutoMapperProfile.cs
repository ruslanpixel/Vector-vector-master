using AutoMapper;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.Application.Models.ServiceTasks;

namespace MeisterSoft.Vector.Application
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<StageTask, TaskModel>();
            CreateMap<UpdateTaskModel, StageTask>();

            CreateMap<ServiceTaskPostModel, StageTask>();
            CreateMap<ServiceTaskPutModel, StageTask>();

            CreateMap<Project, ProjectGetModel>();
            CreateMap<Project, ShortProjectModel>();
            CreateMap<ShortProjectModel, ProjectGetModel>();
            CreateMap<Stage, StageModel>()
                 .ForMember(m => m.Name, e => e.MapFrom(m => m.Name));
            CreateMap<StageIncome, IncomeGetModel>();
            CreateMap<StageExpense, ExpenseGetModel>();

            CreateMap<Team, TeamModel>();

            CreateMap<Counterparty, CounterpartyModel>();
            CreateMap<CounterpartyModel, Counterparty>();

            //todo: правильно настроить весь маппинг и раскоментить
            //Mapper.AssertConfigurationIsValid();
        }
    }
}
