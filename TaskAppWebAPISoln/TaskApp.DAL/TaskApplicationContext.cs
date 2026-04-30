using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskApp.Model;

namespace TaskApp.DAL
{
    public class TaskApplicationContext:DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=TaskTodo;Trusted_Connection=True;");

        }
        public TaskApplicationContext(DbContextOptions<TaskApplicationContext> options) : base(options)
        {
        }

        public TaskApplicationContext() { }

        public DbSet<UserModel> Users { get; set; }
        public DbSet<TaskModel> Tasks { get; set; }
        public DbSet<CategoryModel> Categories { get; set; }

        //Fluent API--Relationships
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    //modelBuilder.Entity<Task>()
        //    //    .HasOne(t=>t.User)
        //    //    .WithOne(u=>u.Task)
        //    //    .HasForeignKey<Task>(t=>t.UserId);

        //    // Define relationships here
        //}
    }
}
