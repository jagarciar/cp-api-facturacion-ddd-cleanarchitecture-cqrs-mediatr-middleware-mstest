using AutoMapper;
using MediatR;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Queries;

namespace TaskManagement.Application.Handlers
{
    public class QueryGetTaskByIdHandler : IRequestHandler<QueryGetTaskById, TaskResponse>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;

        public QueryGetTaskByIdHandler(ITaskRepository taskRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<TaskResponse> Handle(QueryGetTaskById query, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetTaskByIdAsync(query.Id);
            if (task == null)
            {
                throw new Exception($"Task with ID {query.Id} not found.");
            }
            return _mapper.Map<TaskResponse>(task);
        }
    }
}
