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
            var math = school.CreateCourse("Математика", "Основы алгебры");
            var mathGroup = school.CreateGroup(math, teacher, 10);

            // 4. Зачисление студентов в группу
            school.EnrollStudentToGroup(petrov, mathGroup);
            school.EnrollStudentToGroup(ivanov, mathGroup);

            // 5. Добавление оценок через School (после добавления GradeList)
            school.AddGrade(ivanov, mathGroup, 5);
            school.AddGrade(petrov, mathGroup, 4);

            // 6. Вывод оценок
            PrintGrades(school, ivanov, mathGroup);
            PrintGrades(school, petrov, mathGroup);

            // 7. Проверка входа
            var loggedUser = school.Authenticate("ivan@mail.ru", "qwerty123");
            if (loggedUser is Student)
            {
                Console.WriteLine("Иван вошёл как студент.");
            }
            else if (loggedUser is Teacher)
            {
                Console.WriteLine("Иван вошёл как преподаватель (но это странно).");
            }
            Console.WriteLine("Тест завершён.");
        }

        /// <summary>
        /// Заполняет школу тестовыми данными: студенты, преподаватели, курсы, группы.
        /// </summary>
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

            Course music = school.CreateCourse("Музыка", "История музыки и нотная грамота");
            Course english = school.CreateCourse("Английский", "Грамматика и разговорная практика");
            Course logic = school.CreateCourse("Логика", "Основы формальной логики");
            Course computer = school.CreateCourse("Информатика", "Программирование и алгоритмы");

            //Группы
            var logicGroup = school.CreateGroup(logic, klichko, 10);

        }

        /// <summary>
        /// Выводит оценки студента по предмету, либо сообщает что оценок нет.
        /// </summary>
        /// <param name="school">Школа.</param>
        /// <param name="student">Студент.</param>
        /// <param name="group">Группа.</param>
        static void PrintGrades(School school, Student student, Group group)
        {
            var grades = school.GetGrades(student, group);
            if (grades.Count == 0)
            {
                Console.WriteLine($"{student.Name}: оценок нет");
                return;
            }
            Console.WriteLine($"{student.Name} ({group.Course.Name}): {string.Join(", ", grades)}");
        }
    }
}
