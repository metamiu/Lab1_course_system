using System;

namespace CourseSystemApp
{
    public class OnlineCourse : Course
    {
        public string Platform { get; set; }   
        public string Link { get; set; }    

        public OnlineCourse(int id, string title, string description,
                            string platform, string link)
            : base(id, title, description)
        {
            Platform = platform;
            Link = link;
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
            Console.WriteLine("Онлайн курс [{0}] {1}", Id, Title);
            Console.WriteLine("Описание: " + Description);
            Console.WriteLine("Платформа: " + Platform);
            Console.WriteLine("Ссылка: " + Link);
            Console.WriteLine("Преподаватель: " + teacherName);
        }
    }
}
