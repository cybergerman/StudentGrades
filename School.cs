using System;
using System.Collections.Generic;

namespace StudentGrades
{
    public class School
    {

        //Список студентов
        private List<Student> students = new List<Student>();                    
        //email -> User. Пароли зарегистрированных пользователей хранятся здесь
        private Dictionary<string, User> usersByEmail = new Dictionary<string, User>();
        private List<Teacher> teachers = new List<Teacher>();
        private List<Group> groups = new List<Group>();
        private GradeList gradeList = new GradeList();

        //Список всех Course
        public Dictionary<string, Course> Courses { get; } = new Dictionary<string, Course>();
        public List<Group> Groups => groups;


        
        public List<Teacher> Teachers
        {
            get { return teachers; }
        }

        //Общий список оценок
        private GradeList gradeList = new GradeList();






        private string AskEmail()
        {
            string email, input;
            do
            {
                Console.WriteLine("Введите адрес электронной почты в формате example@mail.ru");
                email = Console.ReadLine();
                while (usersByEmail.ContainsKey(email))
                {
                    Console.WriteLine("Этот адрес уже используется в системе");
                    Console.WriteLine("1. Ввести другой email");
                    Console.WriteLine("2. Прервать регистрацию");
                    input = Console.ReadLine();
                    switch (input)
                    {
                        case "1":
                            Console.WriteLine("Введите email");
                            email = Console.ReadLine(); break;
                        case "2": return null;
                        default: Console.WriteLine("Неверный ввод"); break; 
                    }
                }

            }
            while (!Program.IsValidEmail(email));

            return email;
        }

        private string AskName()
        {
            string name;
            do
            {
                Console.WriteLine("Введите своё имя в формате: Иван Иванов.");
                Console.WriteLine("Имя от 6 до 20 символов. Не используйте спецсимволы.");
                name = Console.ReadLine();
            } while (!Program.IsValidName(name));

            return name;
        }
        private string AskPassword()
        {
            string password;
            do
            {
                Console.WriteLine("Установите пароль в формате 8-20 символов. Не используйте спецсимволы.");
                password = Console.ReadLine();
            } while (!Program.IsValidPassword(password));
            return password;
        }

        /// <summary>
        /// Регистрация студента, ввод и валидация.
        /// </summary>
        /// <returns></returns>
        public Student RegisterStudent()
        {
            string email = AskEmail();
            if (email == null) return null;
            string name = AskName();
            string password = AskPassword();
            
            return RegisterStudent(email,name,password);
        }


        /// <summary>
        /// Регистрация студента. Создание Student.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public Student RegisterStudent(string email, string name, string password)
        {
            if (usersByEmail.ContainsKey(email))
            {
                Console.WriteLine("Этот адрес уже используется в системе");
                return null;
            }

            if (!Program.IsValidEmail(email))
            {
                return null;
            }
            if (!Program.IsValidName(name))
            {
                return null;
            }
            if (!Program.IsValidPassword(password))
            {
                return null;
            }

            Student newStudent = new Student(name, email, password);
            students.Add(newStudent);
            usersByEmail[email] = newStudent;
            return newStudent;

        }

        public Teacher RegisterTeacher(string name, string email, string password)
        {
            if (usersByEmail.ContainsKey(email))
            {
                Console.WriteLine("Преподаватель с таким email уже существует");
                return null;
            }
            Teacher newTeacher = new Teacher(name, email, password);
            teachers.Add(newTeacher);
            usersByEmail[email] = newTeacher;
            return newTeacher;
        }

        public Teacher RegisterTeacher()
        {
            Console.WriteLine("Регистрация нового преподавателя");

            string name;
            string email;
            string password;

            // Сначала ввод и проверка email, не мучаем пользователя
            do
            {
                Console.Write("Email: ");
                email = Console.ReadLine();
            } while (!Program.IsValidEmail(email));

            // Проверка на существование
            if (usersByEmail.ContainsKey(email))
            {
                Console.WriteLine("Пользователь с таким email уже существует");
                return null;
            }


            do
            {
                Console.Write("Имя: ");
                name = Console.ReadLine();
            } while (!Program.IsValidName(name));



            do
            {
                Console.Write("Пароль: ");
                { password = Console.ReadLine(); }
            } while (!Program.IsValidPassword(password));

            Teacher newTeacher = new Teacher(name, email, password);
            teachers.Add(newTeacher);
            usersByEmail.Add(email, newTeacher);

            Console.WriteLine("Регистрация успешно завершена!");
            return newTeacher;
        }


        /// <summary>
        /// Проверяет email и password пользователя
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public User Authenticate(string email, string password)
        {
            if (usersByEmail.TryGetValue(email, out User user))
            {
                if (user.Password == password)
                {
                    return user;
                }
                else
                {
                    Console.WriteLine("Неверный пароль");
                }
            }
            else
            {
                Console.WriteLine("Пользователь не найден");
            }
            return null;
        }

        public void AddGrade(Student student, Group group, int grade)
        {
            gradeList.AddGrade(student, group, grade);
        }

        public List<int> GetGrades(Student student, Group group)
        {
            return gradeList.GetGrades(student, group);
        }



    }
}


