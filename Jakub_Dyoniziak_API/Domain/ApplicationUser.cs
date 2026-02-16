using Microsoft.AspNetCore.Identity;

namespace Jakub_Dyoniziak_API.Domain
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Project> OwnedProjects { get; set; }
        public ICollection<TaskItem> AssignedTasks { get; set; }
    }
}
