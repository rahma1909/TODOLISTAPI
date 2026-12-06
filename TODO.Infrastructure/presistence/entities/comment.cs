using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TODO.Infrastructure.presistence.entities
{
    public class comment:basetableEntity
    {
        public string Content { get; set; } = string.Empty;

        public Guid TodoItemId { get; set; }
        public ToDoItem TodoItem { get; set; } = null!;

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
