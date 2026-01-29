using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces
{
    public interface ITaskRepository
    {
        Task AddAsync(TaskItem task);
        Task<IEnumerable<TaskItem>> GetAllAsync(bool? completed = null);
        Task<TaskItem?> GetByIdAsync(Guid id);
        Task UpdateAsync(TaskItem task);
    }

}
