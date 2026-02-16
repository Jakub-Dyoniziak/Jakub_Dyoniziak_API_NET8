namespace Jakub_Dyoniziak_API.DTOs
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string OwnerId { get; set; }
        public List<TaskDto> Tasks { get; set; } = new();
    }
}
