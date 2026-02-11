using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Text;
using TaskList_Usecase.Interfaces;
using TaskList_Usecase.RequestDTO;
using TaskList_Usecase.Response;

namespace TaskList_Usecase.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;
        public TaskService(AppDbContext context)
        {
            this._context = context;

        }
        public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest task)
        {
            var taskItem = new TaskItem
            {
                Title = task.TaskName,
                Description = task.Description,
                Status = "Pending",
            };
            _context.Tasks.Add(taskItem);
            await _context.SaveChangesAsync();

            return new TaskResponse
            {
                TaskId = taskItem.Id,
                TaskName = taskItem.Title,
                TaskStatus = taskItem.Status,
            };
        }

        public async Task AssignUsersToTaskAsync(int taskId, List<int> userIds)
        {
            var taskExists = await _context.Tasks.AnyAsync(t => t.Id == taskId);
            if (!taskExists)
            {
                throw new Exception("Task not found");
            }

            foreach (var userId in userIds)
            {
                var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
                if (!userExists)
                {
                    throw new Exception($"User {userId} doesnt exist");

                    var alreadyAssigned = await _context.TaskAssignments.AnyAsync(a =>
                          a.TaskItemId == taskId &&
                          a.UserId == userId);
                    if (!alreadyAssigned)
                        continue;
                    _context.TaskAssignments.Add(new TaskAssignment
                    {
                        TaskItemId = taskId,
                        UserId = userId,
                    });

                }
                await _context.SaveChangesAsync();
            }
        }
        public async Task<TaskResponse> UpdateTaskStatusAsync(int userId, int taskId, String status)
        {
            var isAssigned = await _context.TaskAssignments.AnyAsync(t =>
                t.TaskItemId == taskId &&
                t.UserId == userId
            );

            if (!isAssigned)
            {
                throw new UnauthorizedAccessException("invalid user ");
            }

            var updateTask = await _context.Tasks.FindAsync(taskId);

            updateTask.Status = status;

            await _context.SaveChangesAsync();

            
            var response = new TaskResponse
            {
                TaskName = updateTask.Title,
                TaskStatus = updateTask.Status
            };

            return response;
        }

    }
    
}
