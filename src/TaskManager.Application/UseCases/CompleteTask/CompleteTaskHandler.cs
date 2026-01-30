using TaskManager.Application.UseCases.CompleteTask;
using TaskManager.Domain.Interfaces;

public class CompleteTaskHandler
{
    private readonly ITaskRepository _taskRepository;

    public CompleteTaskHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task HandleAsync(CompleteTaskCommand command)
    {
        var task = await _taskRepository.GetByIdAsync(command.TaskId);

        if (task == null)
            throw new Exception("Tarefa não encontrada");

        task.Complete();

        await _taskRepository.UpdateAsync(task);
    }
}
