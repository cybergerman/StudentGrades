using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrades;

namespace StudentGrades
{



    internal class Program
    {

        static void Main(string[] args)
        {




            var school = new School();

            // 1. Регистрация двух студентов
            var ivanov = school.RegisterStudent("Иван Иванов", "ivan@mail.ru", "qwerty123");
            var petrov = school.RegisterStudent("Петр Петров", "petr@mail.ru", "qwerty123");

            var chirkov = school.RegisterStudent();
            // 2. Регистрация преподавателя
            var teacher = school.RegisterTeacher("Анна Сергеевна", "anna@mail.ru", "qwerty123");

            // 3. Создание курса и группы
            var math = new Course("Математика", "Основы алгебры");
            var mathGroup = new Group(math, teacher, 10);
            school.Groups.Add(mathGroup);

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





        bool isExit = false;
        bool isSuccess = false;

        bool isExitToMenu = false;

        int menuSelectionIndex;

        int menuTopIndex;



        ////Воспользовались конструктором
        //Student ivanov = new Student("иван иванов", "ivanov@mail.ru", "ivanovstud");

        //Student petrov = school.RegisterStudent("петр петров", "petrov@mail.ru", "petrovstud");
        //Student sidorov = school.RegisterStudent("сидор сидоров", "sidorov@mail.ru", "sidorovstud");
        //Student chirkov = school.RegisterStudent("ярослав чирков", "chirkov@mail.ru", "chirkovstud");




        ////Экземпляры курсов
        //Course mathCourse = new Course("Математика", "Основы алгебры и геометрии");
        //Course musicCourse = new Course("Музыка", "История музыки и нотная грамота");
        //Course englishCourse = new Course("Английский", "Грамматика и разговорная практика");
        //Course logicCourse = new Course("Логика", "Основы формальной логики");
        //Course computerCourse = new Course("Информатика", "Программирование и алгоритмы");




        //Teacher geralt = new Teacher("геральт весемирович", "geralt@mail.ru", "холера");
        //Teacher severus = new Teacher("северус снейп", "severus@mail.ru", "лили поттер");
        //Teacher klichko = new Teacher("виталий кличко", "klichko@mail.ru", "alwaysrighti");
        //Teacher modnikova = new Teacher("татьяна модникова", "modnikova@mail.ru", "fashiondesigns");
        //Teacher danilsidorov = new Teacher("данил сидоров", "danilsidorov@mail.ru", "куда деваться");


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
                return false;
            }
            if (name.Length < 2 || name.Length > 50)
            {
                return false;
            }
            // запрещённые символы: только буквы, пробелы, дефис, апостроф
            foreach (char c in name)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'')
                {
                    return false;
                }

            }
            return true;
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            // простая проверка: содержит @ и точку после @
            int atIndex = email.IndexOf('@');
            if (atIndex < 1)
            {
                return false;
            }

            int dotIndex = email.LastIndexOf('.');
            if (dotIndex < atIndex + 2 || dotIndex == email.Length - 1)
            {
                return false;
            }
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
