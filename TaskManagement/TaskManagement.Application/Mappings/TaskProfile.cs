using AutoMapper;
using TaskManagement.Application.Commands;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.Mappings
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            CreateMap<TaskManagement.Domain.Entities.Task, TaskResponse>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title.Value));

            CreateMap<CommandCreateTask, TaskManagement.Domain.Entities.Task>().
                ConstructUsing(src => new TaskManagement.Domain.Entities.Task(new TaskTitle(src.Title), src.Description));
        }
    }
}
