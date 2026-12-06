using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore
    ;
using TODO.Infrastructure.presistence.entities;
namespace TODO.Infrastructure
{
    public class TODOLISTDbContext : DbContext
    {
        public TODOLISTDbContext(DbContextOptions<TODOLISTDbContext> options):base(options)
                 //ctor accept the param options
                 //==> i will pass the dbcontext as part of my options and send my options to efcore base class
        {
            //guidline
            
            
        }

        public DbSet<User> Users { get; set; }
        
        public DbSet<ToDoList> TodoLists { get; set; }
        public DbSet<ToDoItem> TodoItems { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ToDoItemTag> TodoItemTags { get; set; }
        public DbSet<comment> Comments { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
    }
}
