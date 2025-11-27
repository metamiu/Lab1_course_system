using System;

namespace CourseSystemApp
{
    class Program
    {
        static void Main(string[] args)
        {
            CourseManagementSystem system = new CourseManagementSystem();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine();
                Console.WriteLine("Система управления курсами");
                Console.WriteLine("1 - Добавить преподавателя");
                Console.WriteLine("2 - Добавить студента");
                Console.WriteLine("3 - Создать онлайн курс");
                Console.WriteLine("4 - Создать офлайн курс");
                Console.WriteLine("5 - Назначить/поменять преподавателя на курсе");
                Console.WriteLine("6 - Добавить студента на курс");
                Console.WriteLine("7 - Удалить студента с курса");
                Console.WriteLine("8 - Показать все курсы преподавателя");
                Console.WriteLine("9 - Показать все курсы");
                Console.WriteLine("10 - Показать всех студентов");
                Console.WriteLine("11 - Показать всех преподавателей");
                Console.WriteLine("12 - Удалить курс");
                Console.WriteLine("0 - Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddTeacher(system);
                        break;
                    case "2":
                        AddStudent(system);
                        break;
                    case "3":
                        CreateOnlineCourse(system);
                        break;
                    case "4":
                        CreateOfflineCourse(system);
                        break;
                    case "5":
                        ChangeTeacher(system);
                        break;
                    case "6":
                        AddStudentToCourse(system);
                        break;
                    case "7":
                        RemoveStudentFromCourse(system);
                        break;
                    case "8":
                        ShowCoursesByTeacher(system);
                        break;
                    case "9":
                        system.PrintAllCourses();
                        break;
                    case "10":
                        system.PrintAllStudents();
                        break;
                    case "11":
                        system.PrintAllTeachers();
                        break;
                    case "12":
                        RemoveCourse(system);
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда");
                        break;
                }
            }
        }

        

        static int ReadInt(string message)
        {
            Console.Write(message);
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Введите целое число пожалуйста");
                Console.Write(message);
            }
            return value;
        }

        static void AddTeacher(CourseManagementSystem system)
        {
            int id = ReadInt("Id преподавателя: ");
            Console.Write("Имя: ");
            string firstName = Console.ReadLine();
            Console.Write("Фамилия: ");
            string lastName = Console.ReadLine();
            Console.Write("Должность (учитель математики и т.п.): ");
            string position = Console.ReadLine();

            Teacher teacher = new Teacher(id, firstName, lastName, position);
            system.AddTeacher(teacher);
        }

        static void AddStudent(CourseManagementSystem system)
        {
            int id = ReadInt("Id студента: ");
            Console.Write("Имя: ");
            string firstName = Console.ReadLine();
            Console.Write("Фамилия: ");
            string lastName = Console.ReadLine();
            Console.Write("Группа: ");
            string group = Console.ReadLine();

            Student student = new Student(id, firstName, lastName, group);
            system.AddStudent(student);
        }

        static void CreateOnlineCourse(CourseManagementSystem system)
        {
            int id = ReadInt("Id курса: ");
            Console.Write("Название курса: ");
            string title = Console.ReadLine();
            Console.Write("Описание: ");
            string description = Console.ReadLine();
            Console.Write("Платформа (Moodle, VK и т.п.): ");
            string platform = Console.ReadLine();
            Console.Write("Ссылка: ");
            string link = Console.ReadLine();

            OnlineCourse course = new OnlineCourse(id, title, description, platform, link);

            Console.WriteLine("Выберите преподавателя по Id (или 0 если пока не назначаем):");
            system.PrintAllTeachers();
            int teacherId = ReadInt("Id преподавателя: ");

            if (teacherId != 0)
            {
                Teacher teacher = system.FindTeacherById(teacherId);
                if (teacher != null)
                {
                    course.SetTeacher(teacher);
                }
                else
                {
                    Console.WriteLine("Преподаватель не найден, курс создан без преподавателя");
                }
            }

            system.AddCourse(course);
        }

        static void CreateOfflineCourse(CourseManagementSystem system)
        {
            int id = ReadInt("Id курса: ");
            Console.Write("Название курса: ");
            string title = Console.ReadLine();
            Console.Write("Описание: ");
            string description = Console.ReadLine();
            Console.Write("Корпус: ");
            string building = Console.ReadLine();
            Console.Write("Аудитория: ");
            string classroom = Console.ReadLine();
            int maxStudents = ReadInt("Максимальное число студентов: ");

            OfflineCourse course = new OfflineCourse(id, title, description,
                                                     building, classroom, maxStudents);

            Console.WriteLine("Выберите преподавателя по Id (или 0, если пока не назначаем):");
            system.PrintAllTeachers();
            int teacherId = ReadInt("Id преподавателя: ");

            if (teacherId != 0)
            {
                Teacher teacher = system.FindTeacherById(teacherId);
                if (teacher != null)
                {
                    course.SetTeacher(teacher);
                }
                else
                {
                    Console.WriteLine("Преподаватель не найден, курс создан без преподавателя");
                }
            }

            system.AddCourse(course);
        }

        static void ChangeTeacher(CourseManagementSystem system)
        {
            system.PrintAllCourses();
            int courseId = ReadInt("Id курса: ");

            system.PrintAllTeachers();
            int teacherId = ReadInt("Id нового преподавателя: ");

            bool ok = system.ChangeTeacherForCourse(courseId, teacherId);

            if (!ok)
            {
                Console.WriteLine("Не удалось изменить преподавателя (проверьте Id)");
            }
        }

        static void AddStudentToCourse(CourseManagementSystem system)
        {
            system.PrintAllCourses();
            int courseId = ReadInt("Id курса: ");

            system.PrintAllStudents();
            int studentId = ReadInt("Id студента: ");

            bool ok = system.AddStudentToCourse(courseId, studentId);
            if (!ok)
            {
                Console.WriteLine("Не удалось добавить студента (проверьте Id или курс заполнен)");
            }
        }

        static void RemoveStudentFromCourse(CourseManagementSystem system)
        {
            system.PrintAllCourses();
            int courseId = ReadInt("Id курса: ");

            Course course = system.FindCourseById(courseId);
            if (course == null)
            {
                Console.WriteLine("Курс не найден");
                return;
            }

            course.PrintStudents();
            int studentId = ReadInt("Id студента для удаления: ");

            bool ok = system.RemoveStudentFromCourse(courseId, studentId);
            if (!ok)
            {
                Console.WriteLine("Студент не найден на этом курсе");
            }
        }

        static void ShowCoursesByTeacher(CourseManagementSystem system)
        {
            system.PrintAllTeachers();
            int teacherId = ReadInt("Id преподавателя: ");

            Teacher teacher = system.FindTeacherById(teacherId);
            if (teacher == null)
            {
                Console.WriteLine("Преподаватель не найден");
                return;
            }

            var courses = system.GetCoursesByTeacher(teacherId);

            if (courses.Count == 0)
            {
                Console.WriteLine("У этого преподавателя пока нет курсов");
                return;
            }

            Console.WriteLine("Курсы преподавателя " + teacher.GetFullName() + ":");
            foreach (Course el in courses)
            {
                el.PrintInfo();
                Console.WriteLine();
            }
        }
        static void RemoveCourse(CourseManagementSystem system)
        {
            system.PrintAllCourses();
            int courseId = ReadInt("Id курса для удаления: ");

            bool ok = system.RemoveCourse(courseId);
            if (!ok)
            {
                Console.WriteLine("Курс с таким Id не найден");
            }
            else
            {
                Console.WriteLine("Курс удален");
            }
        }
    }
}

