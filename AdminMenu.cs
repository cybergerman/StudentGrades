using System;
using System.Linq;

namespace StudentGrades
{
    internal class AdminMenu
    {
        private readonly School _school;

        public AdminMenu(School school)
        {
            _school = school;
        }

        public void Show(Admin admin)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== ПАНЕЛЬ АДМИНИСТРАТОРА ({admin.Name}) ===");
                Console.WriteLine("1. Управление курсами.");
                Console.WriteLine("2. Управление группами.");
                Console.WriteLine("3. Управление специализациями.");
                Console.WriteLine("4. Управление преподавателями.");
                Console.WriteLine("0. Выйти из аккаунта.");

                int? choice = ConsoleInput.ReadMenuChoice(4);

                if (choice == null || choice == 0)
                {
                    return;
                }
                if (choice == 1)
                {
                    CoursesMenu();
                }
                else if (choice == 2)
                {
                    GroupsMenu();
                }
                else if (choice == 3)
                {
                    SpecializationMenu();
                }
                else if (choice == 4)
                {
                    TeachersMenu();
                }
            }
        }

        /// <summary>
        /// Управление преподавателями
        /// </summary>
        private void TeachersMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("---УПРАВЛЕНИЕ ПРЕПОДАВАТЕЛЯМИ---");

                if (_school.Teachers.Count == 0)
                {
                    Console.WriteLine("В школе пока не зарегистрировано ни одного преподавателя...");
                    Console.ReadKey();
                    return;
                }

                // Показываем список преподавателей
                Console.WriteLine("Наши преподаватели:");
                for (int i = 0; i < _school.Teachers.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {_school.Teachers[i].Name}");
                }

                int? choice = ConsoleInput.ReadMenuChoice(_school.Teachers.Count, 1, "Выберите преподавателя");

                if (choice == null || choice == 0)
                {
                    return;
                }

                Teacher selectedTeacher = _school.Teachers[choice.Value - 1];
                ShowTeacherCard(selectedTeacher);
            }
        }

        /// <summary>
        /// Карточка преподавателя
        /// </summary>
        /// <param name="teacher">Выбранный преподаватель</param>
        private void ShowTeacherCard(Teacher teacher)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"---ПРЕПОДАВАТЕЛЬ: {teacher.Name} ---");
                Console.WriteLine($"Специализации: {(teacher.Specializations.Count > 0 ? string.Join(", ", teacher.Specializations) : "нет")}");
                Console.WriteLine($"Групп: {teacher.TaughtGroups.Count}");
                Console.WriteLine();

                Console.WriteLine("1. Добавить специализацию.");
                Console.WriteLine("2. Показать группы.");
                Console.WriteLine("0. Назад.");

                int? choice = ConsoleInput.ReadMenuChoice(2);

                if (choice == null || choice == 0)
                {
                    return;
                }

                if (choice == 1)
                {
                    AddSpecialization(teacher);
                }
                else if (choice == 2)
                {
                    ShowTeacherGroups(teacher);
                }
            }
        }

        private void ShowTeacherGroups(Teacher teacher)
        {
            Console.Clear();
            Console.WriteLine($"--- ГРУППЫ: {teacher.Name} ---");

            if (teacher.TaughtGroups.Count == 0)
            {
                Console.WriteLine("Преподаватель пока не ведёт ни одной группы");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < teacher.TaughtGroups.Count; i++)
            {
                Group group = teacher.TaughtGroups[i];
                Console.WriteLine($"{i + 1}. " +
                    $"{group.Course.Name} (Группа #{group.Id}, " +
                    $"мест: {group.VacantPlaces}/{group.TotalPlaces})");
            }

            Console.ReadKey();
        }
        /// <summary>
        /// Добавить специализацию преподавателю
        /// </summary>
        /// <param name="teacher">Выбранный преподаватель</param>
        private void AddSpecialization(Teacher teacher)
        {
            var available = _school.Specializations.Where
                (s => !teacher.Specializations.Contains
                (s, StringComparer.OrdinalIgnoreCase)).ToList();

            if (available.Count == 0)
            {
                Console.WriteLine("\nУ преподавателя уже есть все специализации школы.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nДоступные специализации:");
            for (int i = 0; i < available.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {available[i]}");
            }

            int? choice = ConsoleInput.ReadMenuChoice(available.Count, 1, "Выберите специализацию");
            if (choice == null || choice == 0)
            {
                return;
            }

            string spec = available[choice.Value - 1];
            teacher.AddSpecialization(spec);
            DataStorage.Save(_school);

            Console.WriteLine($"\nСпециализация '{spec}' назначена преподавателю {teacher.Name}.");
            Console.ReadKey();
        }

        /// <summary>
        /// Меню администрирования курсов
        /// </summary>
        private void CoursesMenu()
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

                    string name = ConsoleInput.AskText("Введите название курса (0 - отмена): ");
                    if (name == null)
                    {
                        continue;
                    }

                    string description = ConsoleInput.AskText("Введите описание курса (0 - отмена): ");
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
        private void GroupsMenu()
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
        private void SpecializationMenu()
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
                    string spec = ConsoleInput.AskText("Введите название специализации (0 - отмена): ");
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
    }
}
