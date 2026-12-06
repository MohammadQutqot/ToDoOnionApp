
using core.Entities;
using core.Interfaces;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infra
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly ICurrentUserService _currentUserService;

        public AppDbContext(
            DbContextOptions<AppDbContext> options,
            ICurrentUserService currentUserService) : base(options)
        {
            _currentUserService = currentUserService;
        }

        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<TaskReminder> TaskReminders { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<TaskTag> TaskTags { get; set; }
        public DbSet<TaskAttachment> TaskAttachments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>()
                .HasQueryFilter(t => !t.IsDeleted);

            modelBuilder.Entity<Category>()
                .HasQueryFilter(c => !c.IsDeleted);

            modelBuilder.Entity<TaskReminder>()
                .HasQueryFilter(r => !r.IsDeleted);

            modelBuilder.Entity<Tag>()
                .HasQueryFilter(t => !t.IsDeleted);

            modelBuilder.Entity<TaskTag>()
                .HasQueryFilter(t => !t.IsDeleted);

            modelBuilder.Entity<TaskAttachment>()
                .HasQueryFilter(a => !a.IsDeleted);

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Category)
                .WithMany(c => c.Tasks)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Reminder)
                .WithOne(r => r.TaskItem)
                .HasForeignKey<TaskReminder>(r => r.TaskItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskTag>()
                .HasKey(tt => new { tt.TaskItemId, tt.TagId });

            modelBuilder.Entity<TaskTag>()
                .HasOne(tt => tt.TaskItem)
                .WithMany(t => t.TaskTags)
                .HasForeignKey(tt => tt.TaskItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskTag>()
                .HasOne(tt => tt.Tag)
                .WithMany(t => t.TaskTags)
                .HasForeignKey(tt => tt.TagId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskAttachment>()
                .HasOne(a => a.TaskItem)
                .WithMany(t => t.Attachments)
                .HasForeignKey(a => a.TaskItemId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public override async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var userId = _currentUserService.UserId;

            var deletedTasks = ChangeTracker
                .Entries<TaskItem>()
                .Where(e => e.State == EntityState.Deleted)
                .Select(e => e.Entity)
                .ToList();

            foreach (var task in deletedTasks)
            {
                var reminders = await TaskReminders
                    .IgnoreQueryFilters()
                    .Where(r => r.TaskItemId == task.Id && !r.IsDeleted)
                    .ToListAsync(cancellationToken);

                foreach (var reminder in reminders)
                {
                    reminder.IsDeleted = true;
                    Entry(reminder).State = EntityState.Modified;
                }

                var taskTags = await TaskTags
                    .IgnoreQueryFilters()
                    .Where(tt => tt.TaskItemId == task.Id && !tt.IsDeleted)
                    .ToListAsync(cancellationToken);

                foreach (var taskTag in taskTags)
                {
                    taskTag.IsDeleted = true;
                    Entry(taskTag).State = EntityState.Modified;
                }

                var attachments = await TaskAttachments
                    .IgnoreQueryFilters()
                    .Where(a => a.TaskItemId == task.Id && !a.IsDeleted)
                    .ToListAsync(cancellationToken);

                foreach (var attachment in attachments)
                {
                    attachment.IsDeleted = true;
                    Entry(attachment).State = EntityState.Modified;
                }
            }

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = userId;
                    entry.Entity.IsDeleted = false;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = userId;

                    entry.Property(e => e.CreatedAt).IsModified = false;
                    entry.Property(e => e.CreatedBy).IsModified = false;
                }
                else if (entry.State == EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = userId;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
