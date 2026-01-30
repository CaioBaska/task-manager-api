using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases.GetTask
{
    public class GetTaskHandler
    {
        private readonly ITaskRepository _taskRepository;

        public GetTaskHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<IEnumerable<TaskItem>> Handle(GetTasksQuery query)
        {
            return await _taskRepository.GetAllAsync(query.Completed);
        }
    }
}
