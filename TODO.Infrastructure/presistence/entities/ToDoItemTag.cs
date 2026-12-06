using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TODO.Infrastructure.presistence.entities
{
    public class ToDoItemTag:basetableEntity
    {
        public Guid TodoItemId { get; set; }
        public ToDoItem TodoItem { get; set; } = null!;

        public Guid TagId { get; set; }
        public Tag Tag { get; set; } = null!;
    }
}
