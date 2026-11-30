
using MediatR;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Queries
{
    public record QueryGetAllTasks
    () : IRequest<List<TaskResponse>>;
}
