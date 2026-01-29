using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.ValueObjects;

namespace TaskManager.Application.UseCases.CreateTask
{
    public class CreateTaskHandler
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IFileStorageService _fileStorage;

        public CreateTaskHandler(
            ITaskRepository taskRepository,
            IFileStorageService fileStorage)
        {
            _taskRepository = taskRepository;
            _fileStorage = fileStorage;
        }

        public async Task<Guid> Handle(CreateTaskCommand command)
        {
            var sla = new Sla(command.SlaHours);

            var filePath = await _fileStorage.SaveAsync(
                command.FileName,
                command.FileContent);

            var task = new TaskItem(
                command.Title,
                sla,
                filePath);

            await _taskRepository.AddAsync(task);

            return task.Id;
        }
    }
}
