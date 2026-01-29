using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Infrastructure.Persistence.InMemory
{
    public class TaskRepositoryInMemory : ITaskRepository
    {
        private readonly List<TaskItem> _tasks = new();

        public Task AddAsync(TaskItem task)
        {
            _tasks.Add(task);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<TaskItem>> GetAllAsync(bool? completed = null)
        {
            IEnumerable<TaskItem> query = _tasks;

            if (completed.HasValue)
            {
                query = query.Where(t =>
                    completed.Value
                        ? t.Status == Domain.Enums.TaskItemStatus.Completed
                        : t.Status != Domain.Enums.TaskItemStatus.Completed
                );
            }

            return Task.FromResult(query);
        }

        public Task<TaskItem?> GetByIdAsync(Guid id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(task);
        }

        public Task UpdateAsync(TaskItem task)
        {
            // InMemory: nada a fazer
            return Task.CompletedTask;
        }
    }
}
