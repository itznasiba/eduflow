using Microsoft.EntityFrameworkCore;
using TaskAPI.Core.User;
using TaskAPI.Core.Product;

namespace TaskAPI.DataAccess.Repository
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<UserGroup> UserGroups { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure defaults for User to avoid NOT NULL insert failures
            modelBuilder.Entity<User>(b =>
            {
                b.ToTable("Users");

                b.Property(u => u.IsAdmin)
                 .HasDefaultValue(false);

                // Use SQL Server GETUTCDATE() to default CreatedAt to UTC time on insert
                b.Property(u => u.CreatedAt)
                 .HasDefaultValueSql("GETUTCDATE()");
            });

            // UserGroup join table: composite key + FKs
            modelBuilder.Entity<UserGroup>(builder =>
            {
                builder.ToTable("UserGroups");

                builder.HasKey(ug => new { ug.UserId, ug.GroupId });

                builder.HasOne(ug => ug.User)
                       .WithMany(u => u.UserGroups)
                       .HasForeignKey(ug => ug.UserId)
                       .OnDelete(DeleteBehavior.Cascade);

                builder.HasOne(ug => ug.Group)
                       .WithMany(g => g.UserGroups)
                       .HasForeignKey(ug => ug.GroupId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Group>(b =>
            {
                b.ToTable("Groups");
            });

            modelBuilder.Entity<Product>(b =>
            {
                b.ToTable("Products");
            });
        }
    }
}