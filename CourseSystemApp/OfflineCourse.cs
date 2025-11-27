using System;

namespace CourseSystemApp
{
    public class OfflineCourse : Course
    {
        public string Building { get; set; }   
        public string Classroom { get; set; }  
        public int MaxStudents { get; set; }  

        public OfflineCourse(int id, string title, string description,
                             string building, string classroom, int maxStudents)
            : base(id, title, description)
        {
            Building = building;
            Classroom = classroom;
            MaxStudents = maxStudents;
        }


        public override bool AddStudent(Student student)
        {
            if (students.Count >= MaxStudents)
            {
                Console.WriteLine("Нельзя записать студента. Курс '{0}' уже заполнен.", Title);
                return false;
            }

            return base.AddStudent(student);
        }

        public override void PrintInfo()
        {
            string teacherName;
            if (Teacher != null)
            {
                teacherName = Teacher.GetFullName();
            }
            else
            {
                teacherName = "не назначен";
            }
            Console.WriteLine("Офлайн курс [{0}] {1}", Id, Title);
            Console.WriteLine("Описание: " + Description);
            Console.WriteLine("Корпус: {0}, аудитория: {1}", Building, Classroom);
            Console.WriteLine("Максимум студентов: " + MaxStudents);
            Console.WriteLine("Преподаватель: " + teacherName);
        }
    }
}
