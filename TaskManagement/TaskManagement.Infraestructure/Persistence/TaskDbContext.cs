using Microsoft.EntityFrameworkCore;

namespace TaskManagement.Infraestructure.Persistence
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
        {
        }

        public DbSet<TaskManagement.Domain.Entities.Task> Tasks => Set<TaskManagement.Domain.Entities.Task>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<TaskManagement.Domain.Entities.Task>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.OwnsOne(t => t.Title, title =>
                {
                    title.Property(x => x.Value).IsRequired().HasMaxLength(100);
                });
            });
        }
    }
}
