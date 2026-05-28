using System;
using Microsoft.EntityFrameworkCore;
using WorkManagementLite.Domain.Entities;

namespace WorkManagementLite.Infrastructure
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTask> ProjectTasks { get; set; }
    }
}
