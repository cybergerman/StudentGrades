using System;
using System.Linq;
namespace StudentGrades
{
    /// <summary>
    /// Меню пользователя
    /// </summary>
    internal class Application
    {
        private readonly School _school;
        private readonly AuthMenu _authMenu;
        private readonly StudentMenu _studentMenu;
        private readonly TeacherMenu _teacherMenu;

        /// <summary>
        /// Пользовательский конструктор.
        /// Может принимать готовую школу с данными в качестве аргумента.
        /// </summary>
        public Application(School school)
        {
            _school = school;
            _authMenu = new AuthMenu(school);
            _studentMenu = new StudentMenu(school);
            _teacherMenu = new TeacherMenu(school);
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
        /// Навигационное меню администратора.
        /// </summary>
        /// <param name="admin">Зарегистрированный администратор</param>
        private void ShowAdminMenu(Admin admin)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== ПАНЕЛЬ АДМИНИСТРАТОРА ({admin.Name}) ===");
                Console.WriteLine("1. Управление курсами.");
                Console.WriteLine("2. Управление группами.");
                Console.WriteLine("3. Управление специализациями.");
                Console.WriteLine("0. Выйти из аккаунта.");

                int? choice = ConsoleInput.ReadMenuChoice(3);

                if (choice == null || choice == 0)
                {
                    return;
                }
                if (choice == 1)
                {
                    ShowAdminCoursesMenu();
                }
                else if (choice == 2)
                {
                    ShowAdminGroupsMenu();
                }
                else if (choice == 3)
                {
                    ShowSpecializationMenu();
                }
            }
        }

        /// <summary>
        /// Меню администрирования курсов
        /// </summary>
        private void ShowAdminCoursesMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- УПРАВЛЕНИЕ КУРСАМИ ---");

                // Выводим существующие курсы
                Console.WriteLine("Текущие курсы:");
                foreach (var course in _school.Courses.Values)
                {
                    Console.WriteLine($"- {course.Name} ({course.Description})");
                }
                Console.WriteLine();

                Console.WriteLine("1. Создать новый курс");
                Console.WriteLine("0. Назад");

                int? choice = ConsoleInput.ReadMenuChoice(1);
                if (choice == null || choice == 0)
                {
                    return;
                }

                if (choice == 1)
                {
                    Console.Clear();
                    Console.WriteLine("--- СОЗДАНИЕ КУРСА ---");

                    string name = ConsoleInput.AskText("Введите название курса (0 - отмена)");
                    if (name == null)
                    {
                        continue;
                    }

                    string description = ConsoleInput.AskText("Введите описание курса (0 - отмена)");
                    if (description == null)
                    {
                        continue;
                    }

                    try
                    {
                        _school.CreateCourse(name, description);
                        DataStorage.Save(_school);
                        Console.WriteLine("\n Курс успешно сохранен!");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"\n Ошибка: {ex.Message}");
                    }
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Меню администрирования групп
        /// </summary>
        private void ShowAdminGroupsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- УПРАВЛЕНИЕ ГРУППАМИ ---");

                Console.WriteLine("Текущие группы:");
                foreach (var group in _school.Groups.Values)
                {
                    Console.WriteLine($"- #{group.Id} | {group.Course.Name} " +
                        $"(Ведет: {group.Teacher.Name}, мест: {group.VacantPlaces}/{group.TotalPlaces})");
                }
                Console.WriteLine();

                Console.WriteLine("1. Создать новую группу");
                Console.WriteLine("0. Назад");

                int? choice = ConsoleInput.ReadMenuChoice(1);
                if (choice == null || choice == 0)
                {
                    return;
                }
                if (choice == 1)
                {
                    CreateGroupMenu();
                }
            }
        }

        /// <summary>
        /// Меню создания группы
        /// </summary>
        private void CreateGroupMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- СОЗДАНИЕ ГРУППЫ ---");

                // 1. Выбираем курс (если вернулся null - отмена)
                Course selectedCourse = SelectCourse();
                if (selectedCourse == null)
                {
                    return;
                }

                // 2. Выбираем преподавателя для этого курса
                Teacher selectedTeacher = SelectTeacherForCourse(selectedCourse);
                if (selectedTeacher == null)
                {
                    return;
                }

                // 3. Вводим места и создаем
                bool isCreated = AskPlacesAndCreateGroup(selectedCourse, selectedTeacher);

                if (isCreated)
                {
                    Console.WriteLine("Новая группа успешно создана!");
                    return;
                }
            }
        }
                
        /// <summary>
        /// Меню управления специализациями
        /// </summary>
        private void ShowSpecializationMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- УПРАВЛЕНИЕ СПЕЦИАЛИЗАЦИЯМИ ---");

                Console.WriteLine("Текущие специализации");
                foreach (var spec in _school.Specializations)
                {
                    Console.WriteLine($"- {spec}");
                }
                Console.WriteLine();

                Console.WriteLine("1. Добавить новую специализацию");
                Console.WriteLine("0. Назад");

                int? choice = ConsoleInput.ReadMenuChoice(1);
                if (choice == null || choice == 0)
                {
                    return;
                }

                if (choice == 1)
                {
                    string spec = ConsoleInput.AskText("Введите название специализации (0 - отмена)");
                    if (spec == null)
                    {
                        continue;
                    }
                    try
                    {
                        _school.AddSpecialization(spec);
                        DataStorage.Save(_school);
                        Console.WriteLine($"\n Специализация '{spec}' успешно добавлена!");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"\n Ошибка: {ex.Message}");
                    }
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Выбор курса из зарегистрированных в школе
        /// </summary>
        /// <returns>Курс, для создания группы</returns>
        private Course SelectCourse()
        {
            var courses = _school.Courses.Values.ToList();
            if (courses.Count == 0)
            {
                Console.WriteLine("Сначала создайте хотя бы один курс!");
                Console.ReadKey();
                return null;
            }

            Console.WriteLine("Выберите курс:");
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {courses[i].Name}");
            }

            int? choice = ConsoleInput.ReadMenuChoice(courses.Count);
            if (choice == null || choice == 0)
            {
                return null;
            }
            return courses[choice.Value - 1];
        }

        /// <summary>
        /// Выбор преподавателей с фильтрацией по специализации
        /// </summary>
        /// <param name="course">Курс, для создания группы</param>
        /// <returns>Преподаватель, с необходимой специализацией для ведения курса</returns>
        private Teacher SelectTeacherForCourse(Course course)
        {
            var availableTeachers = _school.Teachers.Where(t => t.Specializations.Contains(course.Name, StringComparer.OrdinalIgnoreCase)).ToList();

            if (availableTeachers.Count == 0)
            {
                Console.WriteLine($"\nНет преподавателей со специализацией '{course.Name}'.");
                Console.ReadKey();
                return null;
            }

            Console.WriteLine("\nВыберите преподавателя:");
            for (int i = 0; i < availableTeachers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableTeachers[i].Name}");
            }

            int? choice = ConsoleInput.ReadMenuChoice(availableTeachers.Count);
            if (choice == null || choice == 0)
            {
                return null;
            }
            return availableTeachers[choice.Value - 1];
        }

        /// <summary>
        /// Запрашиваем количество мест в группе в указанном диапазоне
        /// </summary>
        /// <param name="course">Курс, для создания группы</param>
        /// <param name="teacher">Преподаватель, с необходимой специализацией для ведения курса</param>
        /// <returns>Результат проверки выбранного количества мест при создании группы </returns>
        private bool AskPlacesAndCreateGroup(Course course, Teacher teacher)
        {
            while (true)
            {
                Console.WriteLine("\nВведите количество мест (от 1 до 20):");
                int? places = ConsoleInput.ReadMenuChoice(20, 1, "Мест");

                if (places == null || places == 0)
                {
                    return false;
                }

                try
                {
                    _school.CreateGroup(course, teacher, places.Value);
                    DataStorage.Save(_school);
                    Console.WriteLine($"\n Группа по курсу '{course.Name}' успешно создана!");
                    Console.ReadKey();
                    return true;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"\n Ошибка: {ex.Message}");
                    Console.ReadKey();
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
                ShowAdminMenu(admin);
            }
        }
    }
}