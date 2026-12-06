using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TODO.Infrastructure.presistence.entities
{
    public class ToDoItem:basetableEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? DueDate { get; set; }

        public Guid TodoListId { get; set; }
        public ToDoList TodoList { get; set; } = null!;
        public ICollection<ToDoItemTag> TodoItemTags { get; set; } = new List<ToDoItemTag>();
        public ICollection<comment> Comments { get; set; } = new List<comment>();
    }
}
    