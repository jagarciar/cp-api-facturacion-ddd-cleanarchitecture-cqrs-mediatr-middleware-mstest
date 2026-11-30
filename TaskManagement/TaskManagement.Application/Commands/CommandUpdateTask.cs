using MediatR;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.Commands
{
    public record CommandUpdateTask
    (
        Guid Id,
        string Title,
        string Description,
        bool IsCompleted,
        TaskState State
    ) : IRequest<TaskResponse>;
}
