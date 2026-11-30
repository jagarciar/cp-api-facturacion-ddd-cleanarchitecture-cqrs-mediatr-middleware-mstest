using AutoMapper;
using MediatR;
using TaskManagement.Application.Commands;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Handlers
{
    public class CommandCreateTaskHandler : IRequestHandler<CommandCreateTask, TaskResponse>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;

        public CommandCreateTaskHandler(ITaskRepository taskRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<TaskResponse> Handle(CommandCreateTask command, CancellationToken cancellationToken)
        {
            var task = _mapper.Map<TaskManagement.Domain.Entities.Task>(command)!;
            var createdTask = await _taskRepository.CreateTaskAsync(task);
            return _mapper.Map<TaskResponse>(createdTask);
        }

    }
}
