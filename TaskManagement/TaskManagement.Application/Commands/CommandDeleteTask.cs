using MediatR;

namespace TaskManagement.Application.Commands
{
    public record CommandDeleteTask
    (
        Guid Id
    ):IRequest<bool>;
}
