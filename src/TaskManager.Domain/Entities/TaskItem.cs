using TaskManager.Domain.ValueObjects;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }
        public DateTime SlaDeadline { get; private set; }
        public TaskItemStatus Status { get; private set; }
        public string? FilePath { get; private set; }

        private TaskItem() { }

        public TaskItem(string title, Sla sla, string? filePath)
        {
            Id = Guid.NewGuid();
            Title = title;
            CreatedAt = DateTime.UtcNow;
            SlaDeadline = CreatedAt.AddHours(sla.Hours);
            Status = TaskItemStatus.Pending;
            FilePath = filePath;
        }

        public void Complete()
        {
            Status = TaskItemStatus.Completed;
        }

        public bool IsSlaExpired()
        {
            return DateTime.UtcNow > SlaDeadline && Status != TaskItemStatus.Completed;
        }
    }
}
