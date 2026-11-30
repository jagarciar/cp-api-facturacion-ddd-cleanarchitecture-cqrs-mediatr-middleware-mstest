using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Commands
{
    public record CommandCreateTask
    (
        string Title,
        string Description
    ) : IRequest<TaskResponse>;
}
