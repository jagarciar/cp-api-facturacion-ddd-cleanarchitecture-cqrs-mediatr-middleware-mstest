
using AutoMapper;
using MediatR;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Queries;

namespace TaskManagement.Application.Handlers
{
    public class QueryGetAllTasksHandler : IRequestHandler<QueryGetAllTasks, List<TaskResponse>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;
        public QueryGetAllTasksHandler(ITaskRepository taskRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<List<TaskResponse>> Handle(QueryGetAllTasks query, CancellationToken cancellationToken)
        {
            var tasks = await _taskRepository.GetAllTasksAsync();
            return _mapper.Map<List<TaskResponse>>(tasks);
        }
    }
}
