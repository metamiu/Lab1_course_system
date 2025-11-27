using System; 

namespace CourseSystemApp
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }   
        public string LastName { get; set; }    
        public string GroupNumber { get; set; } 

        public Student(int id, string firstName, string lastName, string groupNumber)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            GroupNumber = groupNumber;
        }

        public string GetFullName()
        {
            return FirstName + " " + LastName;
        }

        public void PrintInfo()
        {
            Console.WriteLine("Студент: {0} ({1}), группа {2}", GetFullName(), Id, GroupNumber);
        }

    }
}
