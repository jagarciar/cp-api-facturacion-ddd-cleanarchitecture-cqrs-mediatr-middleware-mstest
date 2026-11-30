using MediatR;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Queries
{
    public record QueryGetTaskById
    (
        Guid Id
    ):IRequest<TaskResponse>;
}
