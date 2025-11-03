using System.Data.Entity;
using System.Diagnostics;

namespace UsersApp2
{
    internal class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        // Отключаем стандартные инициализаторы EF6
        static ApplicationContext()
        {
            Database.SetInitializer<ApplicationContext>(null);
        }

        public ApplicationContext() : base("DefaultConnection")
        {
            // Лог в Output для диагностики
            this.Database.Log = s => Debug.WriteLine(s);
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Явно фиксируем имя таблицы
            modelBuilder.Entity<User>().ToTable("Users");
            base.OnModelCreating(modelBuilder);
        }
    }
}