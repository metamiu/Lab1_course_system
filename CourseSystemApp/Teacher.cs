using System; 

namespace CourseSystemApp
{
    public class Teacher
    {
        public int Id { get; set; }
        public string FirstName { get; set; } 
        public string LastName { get; set; }  
        public string Position { get; set; }  

        public Teacher(int id, string firstName, string lastName, string position)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Position = position;
        }

        public string GetFullName()
        {
            return FirstName + " " + LastName;
        }

        public void PrintInfo()
        {
            Console.WriteLine("Преподаватель: {0} ({1}), должность: {2}",
                GetFullName(), Id, Position);
        }
        
     }

 }

