using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.SqlServer;
using System.Threading.Tasks;

namespace ToDoApp.Data
{
    public class ToDoListDbContext : DbContext
    {
        #region Singleton Implementation
        private static ToDoListDbContext instance;

        public static ToDoListDbContext? Instance
        {
            get
            {
                if (instance == null)
                    instance = new ToDoListDbContext();

                return instance;
            }
        }

        public static void Initialize()
        {
            var _ = Instance;
        }
        #endregion

        #region DbSets
        public DbSet<Task> Task { get; set; }
        #endregion

        #region Configuration
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-DLPONPD;Database=ToDoList;Trusted_Connection=True;TrustServerCertificate=True"
            );
        }
        #endregion

        #region CRUD

        public List<Task> GetAllTasks()
        {
            return Task.ToList();
        }

        public void AddTask(Task task)
        {
            Task.Add(task);
            SaveChanges();
        }

        public void UpdateTask(Task task)
        {
            Task.Update(task);
            SaveChanges();
        }

        public void DeleteTask(Task task)
        {
            Task.Remove(task);
            SaveChanges();
        }

        #endregion
    }
}
