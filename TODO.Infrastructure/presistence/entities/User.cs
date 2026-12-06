using TODO.Infrastructure.presistence.entities;

namespace TODO.Infrastructure
{
    //create the tables first and after that create the er diagram
    public class User : basetableEntity

    //User:basetableEntity
    //inhertance so when we do the migration the orm will make it part of user table

    //fullname
    //email
    //password
    {
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public ICollection<ToDoList> TodoLists { get; set; } = new List<ToDoList>();
        public ICollection<comment> Comments { get; set; } = new List<comment>();
        public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
    }

    //table

    //properties==>col
    //code first approach ==>create the table in the DB with the efcore 

    //============================NOTE==========================
    //So yes, mapping classes to tables is core to EF Core as an ORM,
    //and migrations are how you push those class-model changes into the database schema over time.
    //snapshot comparision with your current code (migration)

    //dbcontext ==>class heart of efcore 

    ///////////////
    /////id guid 
    /////create at 
    ////// modified at
    ///modified by

    //////////////////////////////////






    //rather to create these cols in every table
    //class file base entity

}