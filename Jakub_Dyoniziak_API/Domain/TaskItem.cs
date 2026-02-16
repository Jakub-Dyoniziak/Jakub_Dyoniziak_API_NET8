namespace Jakub_Dyoniziak_API.Domain
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; }

        public string AssignedUserId { get; set; }
        public ApplicationUser AssignedUser { get; set; }
    }
}
