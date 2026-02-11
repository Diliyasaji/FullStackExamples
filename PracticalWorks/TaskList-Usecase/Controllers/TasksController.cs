using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using TaskList_Usecase.Interfaces;
using TaskList_Usecase.RequestDTO;

namespace TaskList_Usecase.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)
        {
            this._taskService = taskService;
        }


        [Authorize(Roles = "Admin")]
        [HttpPost("tasks")]
        public async Task<IActionResult> CreateTask(CreateTaskRequest task)
        {
            var newTask = await _taskService.CreateTaskAsync(task);
            return Ok(newTask);
        }

        [Authorize]
        [HttpPost("tasks/{taskId}/assign")]
        public async Task<IActionResult> AssignUsersToTask(
        int taskId,
        AssignUsersRequest request)
        {
            await _taskService.AssignUsersToTaskAsync(taskId, request.UserIds);
            return Ok("Users assigned successfully");
        }

        [Authorize]
        [HttpPut("tasks/{taskId}/status")]
        public async Task<IActionResult> UpdateTaskStatus(int taskId, TaskRequest task)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
               );
            var result = await _taskService.UpdateTaskStatusAsync(userId, taskId, task.status);
            if (result == null)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

    }
}
