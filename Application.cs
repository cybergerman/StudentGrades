using System;
using System.Collections.Generic;
using System.Linq;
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
            string password = ConsoleInput.GetHiddenPassword();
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
            else if (user is Admin admin)
            {
                ShowAdminMenu(admin);
            }
        }

        /// <summary>
        /// Регистрация нового пользователя.
        /// </summary>
        private void Register()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("---РЕГИСТРАЦИЯ---");
                Console.WriteLine("Кого вы хотите зарегистрировать");
                Console.WriteLine("1. Студента");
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
                        DataStorage.Save(_school);
                        Console.WriteLine("\n Студент успешно зарегистрирован!");
                    }
                    else if (roleChoice == 2)
                    {
                        // 1. Запрашиваем специализацию
                        var specs = ConsoleInput.AskSpecializations(_school.Specializations);
                        if (specs == null)
                        {
                            continue;
                        }
                        _school.RegisterTeacher(registrationData.Name, registrationData.Email, registrationData.Password, specs);
                        DataStorage.Save(_school);
                        Console.WriteLine("\n Преподаватель успешно зарегистрирован!");
                    }

                    Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
                    Console.ReadKey();
                    return;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("Нажмите любую клавишу, чтобы попробовать снова...");
                    Console.ReadKey();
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

                    Console.Write("Введите название курса: ");
                    string name = ConsoleInput.GetNonEmptyString();
                    if (name == null)
                    {
                        continue;
                    }

                    Console.Write("Введите описание курса: ");
                    string description = ConsoleInput.GetNonEmptyString();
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
                    EnrollStudentToCourse(student);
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
        /// Показать преподавателю его группы
        /// </summary>
        /// <param name="teacher">Преподаватель, прошедший Login</param>
        private void ShowTaughtGroups(Teacher teacher)
        {
            if (teacher.TaughtGroups.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("У вас ещё нет своих групп");
                Console.ReadKey();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("---МОИ ГРУППЫ");
                // 1. Выводим список
                for (int i = 0; i < teacher.TaughtGroups.Count; i++)
                {
                    Group group = teacher.TaughtGroups[i];
                    Console.WriteLine($"{i + 1}. {group.Course.Name} (Группа #{group.Id})");
                }

                Console.WriteLine("0. Назад");

                // 2. Запрашиваем выбор
                int? choice = ConsoleInput.ReadMenuChoice(teacher.TaughtGroups.Count);

                if (choice == null || choice == 0)
                {
                    return;
                }

                // 3. Получаем группу
                Group selectedGroup = teacher.TaughtGroups[choice.Value - 1];

                ShowGroupStudents(teacher, selectedGroup);
            }
        }

        /// <summary>
        /// Показать студенту его оценки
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
                string gradeText = "оценок нет";
                string averageText = "";

                if (grades.Count > 0)
                {
                    gradeText = string.Join(", ", grades);
                    averageText = $" | Средний балл: {grades.Average():F1}";
                }
                Console.WriteLine($"Группа #{group.Id} | Предмет {group.Course.Name} | Оценки: {gradeText}{averageText}");
            }

            Console.WriteLine("Нажмите любую клавишу для возврата");
            Console.ReadKey();
        }

        /// <summary>
        /// Отобразить студентов группы
        /// </summary>
        /// <param name="teacher">Преподаватель группы.</param>
        /// <param name="group">Группа преподавателя</param>
        private void ShowGroupStudents(Teacher teacher, Group group)
        {
            // 1. Проверка на пустоту
            if (group.EnrolledStudents.Count == 0)
            {
                Console.WriteLine("В этой группе пока нет студентов");
                Console.WriteLine("Нажмите любую клавишу для возврата...");
                Console.ReadKey();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"---СТУДЕНТЫ ГРУППЫ {group.Course.Name} (Группа # {group.Id})");
                // 2. Вывод списка оценок
                for (int i = 0; i < group.EnrolledStudents.Count; i++)
                {
                    Student student = group.EnrolledStudents[i];
                    var studentGrades = _school.GetGrades(student, group);

                    // Формируем красивую строку оценок
                    string gradesText = studentGrades.Count > 0 ? string.Join(", ", studentGrades) : "оценок нет";
                    Console.WriteLine($"{i + 1}. {student.Name} | Оценки: {gradesText}");
                }
                Console.WriteLine("\n0. Назад");

                // 3. Меню выбора
                int? choice = ConsoleInput.ReadMenuChoice(group.EnrolledStudents.Count);
                if (choice == null || choice == 0)
                {
                    return;// Возврат в список групп
                }

                // 4. Получаем выбранного студента
                Student selectedStudent = group.EnrolledStudents[choice.Value - 1];

                //5. Выставляем оценку студенту
                GradeStudent(group, selectedStudent, teacher);
            }
        }

        /// <summary>
        /// Выставить оценку студенту
        /// </summary>
        /// <param name="group">Группа преподавателя</param>
        /// <param name="student">Студент группы</param>
        /// <param name="teacher">Преподаватель группы.</param>
        private void GradeStudent(Group group, Student student, Teacher teacher)
        {
            Console.Clear();
            Console.WriteLine("---ВЫСТАВЛЕНИЕ ОЦЕНКИ---");
            Console.WriteLine($"Студент: {student.Name}");
            Console.WriteLine($"Предмет: {group.Course.Name} (Группа #{group.Id})");

            int? grade = ConsoleInput.ReadMenuChoice(5, 2, "Введите оценку");

            if (grade == null || grade == 0)
            {
                return;
            }

            bool isSuccess = _school.AddGrade(student, group, teacher, grade.Value);

            if (isSuccess)
            {
                DataStorage.Save(_school);
                Console.WriteLine("\n Оценка успешно выставлена");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("\n Ошибка: не удалось выставить оценку. Оценка должна быть от 2 до 5");
                Console.ReadKey();
            }
        }

        /// <summary>
        /// Записать студента на курс
        /// </summary>
        /// <param name="student">Студент после Login</param>
        private void EnrollStudentToCourse(Student student)
        {
            Console.Clear();
            Console.WriteLine("---ДОСТУПНЫЕ КУРСЫ---");

            List<Group> availableGroups = new List<Group>();
            // Посмотреть список всех групп(кроме тех в которых студент уже учится)
            foreach (var group in _school.Groups.Values)
            {
                if (!student.Groups.Contains(group) && group.VacantPlaces > 0)
                {
                    availableGroups.Add(group);
                }
            }

            if (availableGroups.Count == 0)
            {
                Console.WriteLine("Нет доступных курсов со свободными местами");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < availableGroups.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableGroups[i].Course.Name} (Группа #{availableGroups[i].Id})");
                Console.WriteLine($"   Описание: {availableGroups[i].Course.Description}");
            }

            int? choice = ConsoleInput.ReadMenuChoice(availableGroups.Count, 1, "Выберите курс для записи");

            if (choice == null || choice == 0)
            {
                return;
            }

            var selectedGroup = availableGroups[choice.Value - 1];
            if (_school.EnrollStudentToGroup(student, selectedGroup))
            {
                DataStorage.Save(_school);
                Console.WriteLine($"Вы успешно зачислены на курс {selectedGroup.Course.Name}");
            }
            else
            {
                Console.WriteLine("Нет свободных мест");
            }

            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey();
            return;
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
                    string spec = ConsoleInput.GetNonEmptyString();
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
            var availableTeachers = _school.Teachers.Where(t => t.Specializations.Contains(course.Name)).ToList();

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