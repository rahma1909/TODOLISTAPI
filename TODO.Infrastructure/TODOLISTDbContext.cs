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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // تطبيق جميع ملفات الإعدادات المنفصلة (IEntityTypeConfiguration) تلقائياً
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TODOLISTDbContext).Assembly);

            // 1. المفتاح المركب وعلاقة Many-to-Many بين ToDoItem و Tag
            modelBuilder.Entity<ToDoItemTag>(entity =>
            {
                entity.HasKey(tt => new { tt.TodoItemId, tt.TagId });

                entity.HasOne(tt => tt.TodoItem)
                      .WithMany(t => t.TodoItemTags)
                      .HasForeignKey(tt => tt.TodoItemId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(tt => tt.Tag)
                      .WithMany(tag => tag.TodoItemTags)
                      .HasForeignKey(tt => tt.TagId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // 2. علاقة User مع ToDoList (واحد إلى متعدد)
            modelBuilder.Entity<ToDoList>(entity =>
            {
                entity.HasOne(l => l.User)
                      .WithMany(u => u.TodoLists)
                      .HasForeignKey(l => l.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // 3. علاقة ToDoList مع ToDoItem (واحد إلى متعدد)
            modelBuilder.Entity<ToDoItem>(entity =>
            {
                entity.HasOne(i => i.TodoList)
                      .WithMany(l => l.TodoItems)
                      .HasForeignKey(i => i.TodoListId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // 4. علاقة ToDoItem مع comment (واحد إلى متعدد)
            modelBuilder.Entity<comment>(entity =>
            {
                entity.HasOne(c => c.TodoItem)
                      .WithMany(i => i.Comments)
                      .HasForeignKey(c => c.TodoItemId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.User)
                      .WithMany(u => u.Comments)
                      .HasForeignKey(c => c.UserId)
                      .OnDelete(DeleteBehavior.Restrict); // أو DeleteBehavior.NoAction
            });

            // 5. علاقة User مع ActivityLog
            modelBuilder.Entity<ActivityLog>(entity =>
            {
                entity.HasOne(a => a.User)
                      .WithMany(u => u.ActivityLogs)
                      .HasForeignKey(a => a.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
