namespace TaskList_Usecase.RequestDTO
{
    public class CreateTaskRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string TaskName { get; internal set; }
    }
}
