using Microsoft.AspNetCore.Http;

namespace TaskManager.API.DTOs;

public class CreateTaskRequest
{
    public string Title { get; set; } = default!;
    public int SlaHours { get; set; }
    public IFormFile File { get; set; } = default!;
}
