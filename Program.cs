using System;

namespace StudentGrades
{



    internal class Program
    {

        static void Main(string[] args)
        {
            var school = new School();
            SeedData(school);

            // 1. Регистрация двух студентов
            var ivanov = school.RegisterStudent("Иван Иванов", "ivan@mail.ru", "qwerty123");
            var petrov = school.RegisterStudent("Петр Петров", "petr@mail.ru", "qwerty123");


            // 2. Регистрация преподавателя
            var teacher = school.RegisterTeacher("Анна Сергеевна", "anna@mail.ru", "qwerty123");

            // 3. Создание курса и группы
            var math = new Course("Математика", "Основы алгебры");
            var mathGroup = new Group(math, teacher, 10);
            school.Groups.Add(mathGroup.Id, mathGroup);

            // 4. Зачисление студентов в группу
            mathGroup.EnrolledStudents.Add(ivanov);
            mathGroup.EnrolledStudents.Add(petrov);

            // 5. Добавление оценок через School (после добавления GradeList)
            // Пока просто заглушка
            // school.AddGrade(ivanov, mathGroup, 5);
            // school.AddGrade(petrov, mathGroup, 4);

            // 6. Проверка входа
            var loggedUser = school.Authenticate("ivan@mail.ru", "qwerty123");
            if (loggedUser is Student)
                Console.WriteLine("Иван вошёл как студент.");
            else if (loggedUser is Teacher)
                Console.WriteLine("Иван вошёл как преподаватель (но это странно).");

            Console.WriteLine("Тест завершён.");
        }

        /// <summary>
        /// Заполняет школу тестовыми данными: студенты, преподаватели, курсы, группы.
        /// </summary>
        /// <param name="school"></param>
        static void SeedData(School school)
        {
            //Студенты
            var chirkov = school.RegisterStudent("ярослав чирков", "chirkov@mail.ru", "chirkovstud");

            //Преподаватели
            var geralt = school.RegisterTeacher("Геральт Весемирович", "geralt@mail.ru", "qwerty123");
            var severus = school.RegisterTeacher("Северус Снегг", "severus@mail.ru", "qwerty123");
            var klichko = school.RegisterTeacher("Виталий Кличко", "klichko@mail.ru", "qwerty123");
            var modnikova = school.RegisterTeacher("Татьяна Модникова", "modnikova@mail.ru", "qwerty123");
            var danilSidorov = school.RegisterTeacher("Данил Сидоров", "danilsidorov@mail.ru", "qwerty123");

            //Курсы
            
            Course music = new Course("Музыка", "История музыки и нотная грамота");
            Course english = new Course("Английский", "Грамматика и разговорная практика");
            Course logic = new Course("Логика", "Основы формальной логики");
            Course computer = new Course("Информатика", "Программирование и алгоритмы");

            //Группы
            var logicGroup = new Group(logic, klichko, 10);
            school.Groups.Add(logicGroup.Id,logicGroup);

        }

        public static int IsInRangeMenuSelection(int menuTopIndex)
        {
            int menuSelectionIndex;
            while (true)
            {
                Console.WriteLine($"Выберите пункт меню от 1 до {menuTopIndex} включительно ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out menuSelectionIndex))
                {
                    if (menuSelectionIndex >= 1 && menuSelectionIndex <= menuTopIndex)
                    {
                        return menuSelectionIndex;
                    }
                }
                else
                {
                    Console.WriteLine("Неверный ввод");
                }
            }
        }
        /// <summary>
        /// Проверка ввода
        /// </summary>
        /// <returns></returns>
        public static string IsSuccessInput()
        {
            bool isSuccess = false;
            string input = "";
            while (!isSuccess)
            {
                input = Console.ReadLine();
                if (input != null)
                {
                    isSuccess = true;

                }
                else
                {
                    Console.WriteLine("Недопустимое значение");
                }

            }
            return input;
        }

        /// <summary>
        /// Проверка ввода
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static bool IsValidInput(string input)
        {
            char[] invalidChars = { '$', '?', '%', '^', '&', '*' };
            return input.Length >= 8 &&
                   input.Length <= 16 &&
                   input.IndexOfAny(invalidChars) < 0;

        }

        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Неверный ввод. Введите имя в формате: Иван Иванов");
                return false;
            }
            if (name.Length < 2 || name.Length > 50)
            {
                Console.WriteLine("Неверный ввод. Введите имя в формате: Иван Иванов");
                return false;
            }
            // запрещённые символы: только буквы, пробелы, дефис, апостроф
            foreach (char c in name)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'')
                {
                    Console.WriteLine("Неверный ввод. Введите имя в формате: Иван Иванов");
                    return false;
                }

            }
            return true;
        }
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Неверный ввод. Введите email в формате example@mail.ru");
                return false;
            }

            // простая проверка: содержит @ и точку после @
            int atIndex = email.IndexOf('@');
            if (atIndex < 1)
            {
                Console.WriteLine("Неверный ввод. Введите email в формате example@mail.ru");
                return false;
            }

            int dotIndex = email.LastIndexOf('.');
            if (dotIndex < atIndex + 2 || dotIndex == email.Length - 1)
            {
                Console.WriteLine("Неверный ввод. Введите email в формате example@mail.ru");
                return false;
            }
            Console.WriteLine("Проверка email успешна.");
            return true;
        }
        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return false;
            }
            if (password.Length < 8 || password.Length > 20)
            {
                return false;
            }
            // запрещённые символы (пример)
            char[] invalidChars = { '$', '?', '%', '^', '&', '*' };
            return password.IndexOfAny(invalidChars) < 0;
        }
    }
}
