using Xunit;
using CourseSystemApp;

namespace CourseSystemApp.Tests
{
    public class CourseManagementSystemTests
    {
        [Fact]
        public void AddStudentToCourse_StudentIsAdded()
        {
            CourseManagementSystem system = new CourseManagementSystem();

            Student student = new Student(1, "Иван", "Очков", "К3112");
            system.AddStudent(student);

            Teacher teacher = new Teacher(1, "Артур", "Нигматов", "Учитель математики");
            system.AddTeacher(teacher);

            OnlineCourse course = new OnlineCourse(10, "C# основы классика", "Описание курса", "ВК", "link");
            course.SetTeacher(teacher);
            system.AddCourse(course);

            bool result = system.AddStudentToCourse(10, 1);

            Assert.True(result);
            Assert.Single(course.GetStudents());
            Assert.Equal(1, course.GetStudents()[0].Id);
        }

        [Fact]
        public void AddStudentToOfflineCourse_WhenCourseIsFull_ReturnsFalse()
        {
            CourseManagementSystem system = new CourseManagementSystem();

            OfflineCourse course = new OfflineCourse(
                20,
                "Релакс",
                "Курс по релаксу",
                "Главный корпус",
                "101",
                1
            );

            system.AddCourse(course);

            Student s1 = new Student(1, "Иван", "Очков", "К3112");
            Student s2 = new Student(2, "Настя", "Криповая", "К3188");

            system.AddStudent(s1);
            system.AddStudent(s2);

            bool first = system.AddStudentToCourse(20, 1);
            bool second = system.AddStudentToCourse(20, 2);

            Assert.True(first);
            Assert.False(second);
            Assert.Single(course.GetStudents());
            Assert.Equal(1, course.GetStudents()[0].Id);
        }

        [Fact]
        public void ChangeTeacherForCourse_ChangesTeacher()
        {
            CourseManagementSystem system = new CourseManagementSystem();

            Teacher oldTeacher = new Teacher(1, "Старый", "Препод", "Учитель физики");
            Teacher newTeacher = new Teacher(2, "Новый", "Препод", "Учитель физики");

            system.AddTeacher(oldTeacher);
            system.AddTeacher(newTeacher);

            OnlineCourse course = new OnlineCourse(5, "Физика", "Курс по физике", "Мудл", "link");
            course.SetTeacher(oldTeacher);
            system.AddCourse(course);

            bool result = system.ChangeTeacherForCourse(5, 2);

            Assert.True(result);
            Assert.Equal(2, course.Teacher.Id);
        }

        [Fact]
        public void RemoveCourse_RemovesCourseFromSystem()
        {
            CourseManagementSystem system = new CourseManagementSystem();

            OnlineCourse course = new OnlineCourse(10, "Тестовый курс", "Описание", "Степик", "link");
            system.AddCourse(course);

            bool removed = system.RemoveCourse(10);
            Course found = system.FindCourseById(10);

            Assert.True(removed);
            Assert.Null(found);
        }

        [Fact]
        public void RemoveStudentFromCourse_StudentIsRemoved()
        {
            CourseManagementSystem system = new CourseManagementSystem();

            Student student = new Student(1, "Иван", "Очков", "К3112");
            system.AddStudent(student);

            OnlineCourse course = new OnlineCourse(10, "C# основы классика", "Описание", "ВК", "link");
            system.AddCourse(course);

            bool addResult = system.AddStudentToCourse(10, 1);
            Assert.True(addResult);
            Assert.Single(course.GetStudents());

            bool removeResult = system.RemoveStudentFromCourse(10, 1);

            Assert.True(removeResult);
            Assert.Empty(course.GetStudents());
        }
    }
}

