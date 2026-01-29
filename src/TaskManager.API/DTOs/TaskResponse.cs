namespace TaskManager.API.DTOs;

public class TaskResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime SlaDeadline { get; set; }
    public string Status { get; set; } = default!;
}
