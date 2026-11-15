using System;

namespace StudentGrades
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //1. Создаем Школу
            var school = new School();
            //2. Заполняем тестовыми данными
            SeedData(school);
            //3. Передаем и запускаем
            var app = new Application(school);
            app.Run();                    
        }

        /// <summary>
        /// Заполняет школу тестовыми данными: студенты, преподаватели, курсы, группы.
        /// </summary>
        static void SeedData(School school)
        {
            //Студенты
            var chirkov = school.RegisterStudent("ярослав чирков", "chirkov@mail.ru", "chirkovstud");
            var ivanov = school.RegisterStudent("Иван Иванов", "ivan@mail.ru", "qwerty123");
            var petrov = school.RegisterStudent("Петр Петров", "petr@mail.ru", "qwerty123");

            //Преподаватели
            var geralt = school.RegisterTeacher("Геральт Весемирович", "geralt@mail.ru", "qwerty123");
            var severus = school.RegisterTeacher("Северус Снегг", "severus@mail.ru", "qwerty123");
            var klichko = school.RegisterTeacher("Виталий Кличко", "klichko@mail.ru", "qwerty123");
            var modnikova = school.RegisterTeacher("Татьяна Модникова", "modnikova@mail.ru", "qwerty123");
            var danilSidorov = school.RegisterTeacher("Данил Сидоров", "danilsidorov@mail.ru", "qwerty123");
            var teacher = school.RegisterTeacher("Анна Сергеевна", "anna@mail.ru", "qwerty123");
            //Курсы

            Course music = school.CreateCourse("Музыка", "История музыки и нотная грамота");
            Course english = school.CreateCourse("Английский", "Грамматика и разговорная практика");
            Course logic = school.CreateCourse("Логика", "Основы формальной логики");
            Course computer = school.CreateCourse("Информатика", "Программирование и алгоритмы");
            var math = school.CreateCourse("Математика", "Основы алгебры");

            //Группы
            var logicGroup = school.CreateGroup(logic, klichko, 10);
            var mathGroup = school.CreateGroup(math, teacher, 10);

            //Зачисление студентов в группу
            school.EnrollStudentToGroup(petrov, mathGroup);
            school.EnrollStudentToGroup(ivanov, mathGroup);

            //Добавление оценок
            school.AddGrade(ivanov, mathGroup, 5);
            school.AddGrade(petrov, mathGroup, 4);            
        }        
    }
}
