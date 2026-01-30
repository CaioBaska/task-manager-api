using Microsoft.AspNetCore.Mvc;
using TaskManager.API.DTOs;
using TaskManager.Application.UseCases.CompleteTask;
using TaskManager.Application.UseCases.CreateTask;
using TaskManager.Application.UseCases.GetTask;
using TaskManager.Domain.Interfaces;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly CreateTaskHandler _createTaskHandler;
    private readonly GetTaskHandler _getTaskHandler;
    private readonly CompleteTaskHandler _completeTaskHandler;


    public TasksController(CreateTaskHandler createTaskHandler, GetTaskHandler getTaskHandler, CompleteTaskHandler completeTaskHandler)
    {
        _getTaskHandler = getTaskHandler;
        _createTaskHandler = createTaskHandler;
        _completeTaskHandler = completeTaskHandler;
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

    [HttpPatch("{id}/complete")]
    public async Task<IActionResult> CompleteTask(Guid id)
    {
        await _completeTaskHandler.HandleAsync(
            new CompleteTaskCommand(id)
        );

        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool? completed)
    {
        var query = new GetTasksQuery
        {
            Completed = completed
        };

        var tasks = await _getTaskHandler.Handle(query);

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
