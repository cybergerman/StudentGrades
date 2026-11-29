namespace StudentGrades
{
    /// <summary>
    /// Заполнение школы тестовыми данными
    /// </summary>
    internal class DataSeeder
    {
        public static void Seed(School school)
        {
            //Администратор
            var admin = school.RegisterAdmin("Главный админ", "admin@mail.ru", "admin123");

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
            var annaSergeevna = school.RegisterTeacher("Анна Сергеевна", "anna@mail.ru", "qwerty123");

            //Курсы
            Course music = school.CreateCourse("Музыка", "История музыки и нотная грамота");
            Course english = school.CreateCourse("Английский", "Грамматика и разговорная практика");
            Course logic = school.CreateCourse("Логика", "Основы формальной логики");
            Course computer = school.CreateCourse("Информатика", "Программирование и алгоритмы");
            var math = school.CreateCourse("Математика", "Основы алгебры");

            //Группы
            var logicGroup = school.CreateGroup(logic, annaSergeevna, 10);
            var mathGroup1 = school.CreateGroup(math, annaSergeevna, 10);
            var mathGroup2 = school.CreateGroup(math, annaSergeevna, 5);
            var mathGroup3 = school.CreateGroup(math, annaSergeevna, 1);


            //Зачисление студентов в группу
            school.EnrollStudentToGroup(petrov, mathGroup1);
            school.EnrollStudentToGroup(ivanov, mathGroup1);
            school.EnrollStudentToGroup(petrov, mathGroup2);
            school.EnrollStudentToGroup(ivanov, mathGroup3);


            //Добавление оценок
            school.AddGrade(ivanov, mathGroup1, annaSergeevna, 5);
            school.AddGrade(petrov, mathGroup1, annaSergeevna, 4);
        }
    }
}
