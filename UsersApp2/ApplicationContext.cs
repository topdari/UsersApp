using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using UsersApp2;



namespace UsersApp2
{
    internal class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public ApplicationContext() : base("DefaultConnection")
        { 
            
            Database.SetInitializer(new CreateDatabaseIfNotExists<ApplicationContext>());
        }

    }
}

