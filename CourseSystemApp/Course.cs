using System;
using System.Collections.Generic;

namespace CourseSystemApp
{
    public abstract class Course
    {
        protected List<Student> students = new List<Student>();

        public int Id { get; set; }
        public string Title { get; set; }       
        public string Description { get; set; } 
        public Teacher Teacher { get; private set; }

        public Course(int id, string title, string description)
        {
            Id = id;
            Title = title;
            Description = description;
        }

        public void SetTeacher(Teacher teacher)
        {
            Teacher = teacher;
        }

        public virtual bool AddStudent(Student student)
        {
            if (student == null)
                return false;

            if (!students.Contains(student))
            {
                students.Add(student);
                return true;
            }

            return false;
        }

        public bool RemoveStudent(Student student)
        {
            if (student == null)
                return false;

            return students.Remove(student);
        }

        public List<Student> GetStudents()
        {
            return students;
        }

        public void PrintStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("На курс пока никто не записан");
                return;
            }

            Console.WriteLine("Студенты курса {0}:", Title);
            foreach (Student el in students)
            {
                Console.WriteLine("- {0} (Id: {1}, группа {2})",
                    el.GetFullName(), el.Id, el.GroupNumber);
            }
        }

        public abstract void PrintInfo();
    }
}
