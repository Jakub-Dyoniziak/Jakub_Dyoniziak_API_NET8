namespace Jakub_Dyoniziak_API.DTOs
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int ProjectId { get; set; }
        public string? AssignedUserId { get; set; }
    }
}
