using System;
namespace StudentGrades
{
    /// <summary>
    /// Меню пользователя
    /// </summary>
    internal class Application
    {
        private School _school;

        /// <summary>
        /// Пользовательский конструктор.
        /// Может принимать готовую школу с данными в качестве аргумента.
        /// </summary>
        public Application(School school)
        {
            _school = school;
        }

        /// <summary>
        /// Начальное меню.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===ЭЛЕКТРОННЫЙ ЖУРНАЛ===");
                Console.WriteLine("1. Войти");
                Console.WriteLine("2. Зарегистрироваться");
                Console.WriteLine("0. Выход");

                int? choice = ConsoleInput.ReadMenuChoice(2);

                if (choice == null || choice == 0)
                {
                    return;
                }
                if (choice == 1)
                {
                    Login();
                }
                if (choice == 2)
                {
                    Register();
                }
            }
        }

        /// <summary>
        /// Логин. Ввод email и пароля.
        /// </summary>
        private void Login()
        {
            Console.Clear();
            Console.WriteLine("---ВХОД---");

            Console.Write("Email: ");
            string email = ConsoleInput.GetNonEmptyString();
            if (email == null)
            {
                return;
            }

            Console.Write("Пароль: ");
            string password = ConsoleInput.GetNonEmptyString();
            if (password == null)
            {
                return;
            }

            User user = _school.Authenticate(email, password);

            if (user == null)
            {
                Console.WriteLine("\nОшибка: неверный email или пароль");
                Console.WriteLine("Нажмите любую клавишу для возврата...");
                Console.ReadKey();
                return;
            }

            if (user is Student student)
            {
                ShowStudentMenu(student);
            }
            else if (user is Teacher teacher)
            {
                ShowTeacherMenu(teacher);
            }
        }

        /// <summary>
        /// Регистрация нового пользователя.
        /// </summary>
        private void Register()
        {
            Console.Clear();
            Console.WriteLine("---РЕГИСТРАЦИЯ---");
            Console.WriteLine("Кого вы хотите зарегистрировать");
            Console.WriteLine("1. Студента ");
            Console.WriteLine("2. Преподавателя");
            Console.WriteLine("0. Отмена");

            int? roleChoice = ConsoleInput.ReadMenuChoice(2);
            if (roleChoice == null || roleChoice == 0)
            {
                return;
            }

            UserData registrationData = ConsoleInput.AskUserData();
            if (registrationData == null)
            {
                return;
            }

            try
            {
                if (roleChoice == 1)
                {
                    _school.RegisterStudent(registrationData.Name, registrationData.Email, registrationData.Password);
                    Console.WriteLine("\n Студент успешно зарегистрирован!");
                }
                else if (roleChoice == 2)
                {
                    _school.RegisterTeacher(registrationData.Name, registrationData.Email, registrationData.Password);
                    Console.WriteLine("\n Преподаватель успешно зарегистрирован!");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadKey();
        }

        /// <summary>
        /// Навигационное меню студента.
        /// </summary>
        /// <param name="student">Зарегистрированный студент.</param>
        private void ShowStudentMenu(Student student)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Привет, студент {student.Name}!");
                Console.WriteLine("1. Показать мои оценки.");
                Console.WriteLine("2. Записаться на новый курс.");
                Console.WriteLine("0. Выйти из аккаунта.");

                int? choice = ConsoleInput.ReadMenuChoice(2);

                if (choice == null || choice == 0)
                {
                    return;
                }
                if (choice == 1)
                {
                    ShowStudentGrades(student);
                }
                else if (choice == 2)
                {
                    Console.WriteLine("Функция в разработке. Нажмите любую клавишу...");
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Навигационное меню преподавателя.
        /// </summary>
        /// <param name="teacher">Зарегистрированный преподаватель</param>
        private void ShowTeacherMenu(Teacher teacher)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Привет, преподаватель {teacher.Name}");
                Console.WriteLine("1. Мои группы (управление оценками).");
                Console.WriteLine("0. Выйти из аккаунта. ");

                int? choice = ConsoleInput.ReadMenuChoice(1);

                if (choice == null || choice == 0)
                {
                    return;
                }
                if (choice == 1)
                {
                    ShowTaughtGroups(teacher);
                }                                
            }
        }

        /// <summary>
        /// Показать группы преподавателя
        /// </summary>
        /// <param name="teacher">Преподаватель, прошедший Login</param>
        private void ShowTaughtGroups(Teacher teacher)
        {
            if (teacher.TaughtGroups.Count == 0)
            {
                Console.WriteLine("У вас ещё нет своих групп");
                Console.ReadKey();
                return;
            }
            for (int i = 0; i < teacher.TaughtGroups.Count; i++)
            {
                Group group = teacher.TaughtGroups[i];
                Console.WriteLine($"{i + 1}. {group.Course.Name} (Группа #{group.Id})");
            }

            Console.WriteLine("0. Назад");

            int? choice = ConsoleInput.ReadMenuChoice(teacher.TaughtGroups.Count);

            if (choice == null || choice == 0)
            {
                return;
            }

            Group selectedGroup = teacher.TaughtGroups[choice.Value - 1];

            Console.WriteLine($"\nВыбрана группа: {selectedGroup.Course.Name} (Группа #{selectedGroup.Id})");
            Console.WriteLine("Нажмите любую клавишу для перехода к студентам");
            Console.ReadKey();
        }

        /// <summary>
        /// Показать оценки студента.
        /// </summary>
        /// <param name="student">Зарегистрированный студент</param>
        private void ShowStudentGrades(Student student)
        {
            Console.Clear();
            Console.WriteLine("---МОИ ОЦЕНКИ---");

            if (student.Groups.Count == 0)
            {
                Console.WriteLine("Вы пока не зачислены ни в одну группу.");
                Console.WriteLine("Нажмите любую клавишу для возврата.");
                Console.ReadKey();
                return;
            }

            foreach (var group in student.Groups)
            {
                var grades = _school.GetGrades(student, group);

                string gradeText = grades.Count > 0 ? string.Join(", ", grades) : "оценок нет";

                Console.WriteLine($"Предмет {group.Course.Name} | Оценки: {gradeText}");
            }

            Console.WriteLine("Нажмите любую клавишу для возврата");
            Console.ReadKey();
        }


    }
}
