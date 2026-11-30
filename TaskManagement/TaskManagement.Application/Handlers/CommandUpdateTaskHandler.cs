
using AutoMapper;
using MediatR;
using TaskManagement.Application.Commands;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.Handlers
{
    public class CommandUpdateTaskHandler : IRequestHandler<CommandUpdateTask, TaskResponse>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;

        public CommandUpdateTaskHandler(ITaskRepository taskRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<TaskResponse> Handle(CommandUpdateTask command, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetTaskByIdAsync(command.Id);
            if(task == null)
            {
                throw new Exception($"Task with ID {command.Id} not found.");
            }
            task.Update(new TaskTitle(command.Title), command.Description, command.IsCompleted, command.State);
            var updatedTask = await _taskRepository.UpdateTaskAsync(task);  
            return _mapper.Map<TaskResponse>(updatedTask);
        }
    }
}
