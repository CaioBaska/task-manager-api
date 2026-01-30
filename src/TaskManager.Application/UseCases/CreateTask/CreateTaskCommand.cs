namespace TaskManager.Application.UseCases.CreateTask
{
    public class CreateTaskCommand
    {
        public string Title { get; init; } = default!;
        public int SlaHours { get; init; }
        public string FileName { get; init; } = default!;
        public Stream FileContent { get; init; } = default!;
    }
}
