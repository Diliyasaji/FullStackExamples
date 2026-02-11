using TaskList_Usecase.RequestDTO;
using TaskList_Usecase.Response;

namespace TaskList_Usecase.Interfaces
{
    public interface ITaskService 
    {
        Task<TaskResponse> CreateTaskAsync(CreateTaskRequest task);
        Task AssignUsersToTaskAsync(int taskId, List<int> userIds);
        Task<TaskResponse> UpdateTaskStatusAsync(int userId, int taskId, string status);
    }
}
