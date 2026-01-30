using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Application.UseCases.CompleteTask
{
    public record CompleteTaskCommand(Guid TaskId);
}
