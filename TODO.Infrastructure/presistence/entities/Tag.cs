using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TODO.Infrastructure.presistence.entities
{
    public class Tag:basetableEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Color { get; set; }
        public ICollection<ToDoItemTag> TodoItemTags { get; set; } = new List<ToDoItemTag>();
    }
}

