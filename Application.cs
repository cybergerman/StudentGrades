using System;

namespace StudentGrades
{
    /// <summary>
    /// Меню пользователя
    /// </summary>
    internal class Application
    {
        private readonly AuthMenu _authMenu;
        private readonly StudentMenu _studentMenu;
        private readonly TeacherMenu _teacherMenu;
        private readonly AdminMenu _adminMenu;

        /// <summary>
        /// Пользовательский конструктор.
        /// Может принимать готовую школу с данными в качестве аргумента.
        /// </summary>
        public Application(School school)
        {
            _authMenu = new AuthMenu(school);
            _studentMenu = new StudentMenu(school);
            _teacherMenu = new TeacherMenu(school);
            _adminMenu = new AdminMenu(school);
        }

        /// <summary>
        /// Начальное меню.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ЭЛЕКТРОННЫЙ ЖУРНАЛ ===");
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
                    User loginUser = _authMenu.ShowLogin();
                    if (loginUser != null)
                    {
                        Navigate(loginUser);
                    }
                }
                if (choice == 2)
                {
                    _authMenu.ShowRegister();
                }
            }
        }

        /// <summary>
        /// Распределение пользователя по меню в зависимости от роли
        /// </summary>
        /// <param name="user">Пользователь после Login</param>
        private void Navigate(User user)
        {
            if (user is Student student)
            {
                _studentMenu.Show(student);
            }
            else if (user is Teacher teacher)
            {
                _teacherMenu.Show(teacher);
            }
            else if (user is Admin admin)
            {
                _adminMenu.Show(admin);
            }
        }
    }
}