using Microsoft.EntityFrameworkCore;

namespace Server
{
    public class TasksDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public TasksDbContext(DbContextOptions<TasksDbContext> options) : base(options) { }

        public DbSet<Task> Tasks { get; set; } = null!;
    }
}
