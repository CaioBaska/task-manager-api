using Microsoft.AspNetCore.Mvc;
using TaskManager.API.DTOs;
using TaskManager.Application.UseCases.CreateTask;
using TaskManager.Domain.Interfaces;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly CreateTaskHandler _createTaskHandler;
    private readonly ITaskRepository _taskRepository;

    public TasksController(
        CreateTaskHandler createTaskHandler,
        ITaskRepository taskRepository)
    {
        _createTaskHandler = createTaskHandler;
        _taskRepository = taskRepository;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateTaskRequest request)
    {
        using var stream = request.File.OpenReadStream();

        var command = new CreateTaskCommand
        {
            Title = request.Title,
            SlaHours = request.SlaHours,
            FileName = request.File.FileName,
            FileContent = stream
        };

        var id = await _createTaskHandler.Handle(command);

        return CreatedAtAction(nameof(GetAll), new { id }, null);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool? completed)
    {
        var tasks = await _taskRepository.GetAllAsync(completed);

        var response = tasks.Select(t => new TaskResponse
        {
            Id = t.Id,
            Title = t.Title,
            CreatedAt = t.CreatedAt,
            SlaDeadline = t.SlaDeadline,
            Status = t.Status.ToString()
        });

        return Ok(response);
    }
}
