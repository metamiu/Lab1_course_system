using System;
using System.Collections.Generic;

namespace CourseSystemApp
{
    public class CourseManagementSystem
    {
        private List<Student> students = new List<Student>();
        private List<Teacher> teachers = new List<Teacher>();
        private List<Course> courses = new List<Course>();

        public void AddStudent(Student student)
        {
            if (student != null)
                students.Add(student);
        }

        public Student FindStudentById(int id)
        {
            foreach (Student el in students)
            {
                if (el.Id == id)
                    return el;
            }
            return null;
        }

        public void PrintAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Студентов пока нет");
                return;
            }

            Console.WriteLine("Список студентов:");
            foreach (Student el in students)
            {
                el.PrintInfo();
            }
        }

        public void AddTeacher(Teacher teacher)
        {
            if (teacher != null)
                teachers.Add(teacher);
        }

        public Teacher FindTeacherById(int id)
        {
            foreach (Teacher el in teachers)
            {
                if (el.Id == id)
                    return el;
            }
            return null;
        }

        public void PrintAllTeachers()
        {
            if (teachers.Count == 0)
            {
                Console.WriteLine("Преподавателей пока нет");
                return;
            }

            Console.WriteLine("Список преподавателей:");
            foreach (Teacher el in teachers)
            {
                el.PrintInfo();
            }
        }

        public void AddCourse(Course course)
        {
            if (course != null)
                courses.Add(course);
        }

        public Course FindCourseById(int id)
        {
            foreach (Course el in courses)
            {
                if (el.Id == id)
                    return el;
            }
            return null;
        }

        public void PrintAllCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("Курсов пока нет");
                return;
            }

            Console.WriteLine("Список курсов:");
            foreach (Course el in courses)
            {
                el.PrintInfo();
                Console.WriteLine("Записано студентов: " + el.GetStudents().Count);
                Console.WriteLine();
            }
        }

        public bool ChangeTeacherForCourse(int courseId, int teacherId)
        {
            Course course = FindCourseById(courseId);
            Teacher teacher = FindTeacherById(teacherId);

            if (course == null || teacher == null)
                return false;

            course.SetTeacher(teacher);
            return true;
        }

        public bool AddStudentToCourse(int courseId, int studentId)
        {
            Course course = FindCourseById(courseId);
            Student student = FindStudentById(studentId);

            if (course == null || student == null)
                return false;

            return course.AddStudent(student);
        }

        public bool RemoveStudentFromCourse(int courseId, int studentId)
        {
            Course course = FindCourseById(courseId);
            Student student = FindStudentById(studentId);

            if (course == null || student == null)
                return false;

            return course.RemoveStudent(student);
        }
                public List<Course> GetCoursesByTeacher(int teacherId)
        {
            List<Course> result = new List<Course>();

            foreach (Course el in courses)
            {
                if (el.Teacher != null && el.Teacher.Id == teacherId)
                    result.Add(el);
            }

            return result;
        }
        public bool RemoveCourse(int courseId)
        {
            Course course = FindCourseById(courseId);
            if (course == null)
                return false;

            return courses.Remove(course);
        }
    }
}
