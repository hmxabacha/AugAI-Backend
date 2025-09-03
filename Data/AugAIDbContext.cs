
using AugAI.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Xml.Serialization;

namespace AugAI.Data
{
    public class AugAIDbContext : DbContext
    {
        public AugAIDbContext(DbContextOptions<AugAIDbContext> options) : base(options) { }
        public DbSet<SecurityGroup> SecurityGroups { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<FileEntity> Files { get; set; }

        public DbSet<StudentDetail> StudentsDetail { get; set; }

        public DbSet<TeacherDedail> TeachersDetail { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SecurityGroup>()
                .ToTable("SecurityGroup")
                .Property(e => e.sqId)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<User>()
                .ToTable("Users");

            modelBuilder.Entity<FileEntity>()
                .HasIndex(f => new { f.UserId, f.FileName })
                .IsUnique();
        }

    }
}
