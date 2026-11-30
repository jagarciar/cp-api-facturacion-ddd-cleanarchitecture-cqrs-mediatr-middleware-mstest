using MediatR;
using TaskManagement.Application.Commands;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Handlers
{
    public class CommandDeleteTaskHandler : IRequestHandler<CommandDeleteTask, bool>
    {
        private readonly ITaskRepository _taskRepository;

        public CommandDeleteTaskHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<bool> Handle(CommandDeleteTask command, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetTaskByIdAsync(command.Id);
            if (task == null)
            {
                throw new Exception($"Task with ID {command.Id} not found.");
            }
           return await _taskRepository.DeleteTaskAsync(command.Id);
        }
    }
}
