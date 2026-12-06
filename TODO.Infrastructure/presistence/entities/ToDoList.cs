using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

 namespace TODO.Infrastructure.presistence.entities
{
    public class ToDoList:basetableEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public Guid UserId { get; set; }

       
        public User User { get; set; } = null!;
        //navigation property many-one ,one-to-one
        //inorder to create dependancies-fetch data
        public ICollection<ToDoItem> TodoItems { get; set; } = new List<ToDoItem>();
   //collection nav prop
   //mamy-to many ,one to many
    }
}

