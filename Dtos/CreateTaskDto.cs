namespace TaskManagerApi.Dtos
{
    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
