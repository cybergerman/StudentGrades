using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrades_BACKUP;

namespace StudentGrades_BACKUP
{



    internal class Program
    {

        static void Main(string[] args)
        {

            //        ///////////////////////////////////////////////////////


            var school = new School();

            // 1. Регистрация двух студентов
            var ivanov = school.RegisterStudent("Иван Иванов", "ivan@mail.ru", "qwerty123");
            var petrov = school.RegisterStudent("Петр Петров", "petr@mail.ru", "qwerty123");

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
            // Пока просто заглушка, но скоро мы добавим этот метод
            // school.AddGrade(ivanov, mathGroup, 5);
            // school.AddGrade(petrov, mathGroup, 4);

            // 6. Проверка входа
            var loggedUser = school.LoginCheck("ivan@mail.ru", "qwerty123");
            if (loggedUser is Student)
                Console.WriteLine("Иван вошёл как студент.");
            else if (loggedUser is Teacher)
                Console.WriteLine("Иван вошёл как преподаватель (но это странно).");

            Console.WriteLine("Тест завершён.");
        }




        //        //////////////////////////////////////////////////////
        //        //выход из программы
        //        bool isExit = false;

        //        bool isSuccess = false;

        //        //выход в меню
        //        bool isExitToMenu = false;

        //        //тип профиля - студент или учитель.
        //        string loginRole;



        //        //Выбор в меню
        //        int menuSelectionIndex;

        //        //Перенести всю UI логику в отдельный класс UI?
        //        //Верхняя граница меню/подменю
        //        int menuTopIndex;
        //        Console.WriteLine("Hello, Students!");
        //        Console.WriteLine("Hello, Teachers!");
        //    }

        //        //Экземпляр школы
        //        //School school = new School();

        //        ////Воспользовались конструктором
        //        //Student ivanov = new Student("иван иванов", "ivanov@mail.ru", "ivanovstud");

        //        //Student petrov = school.RegisterStudent("петр петров", "petrov@mail.ru", "petrovstud");
        //        //Student sidorov = school.RegisterStudent("сидор сидоров", "sidorov@mail.ru", "sidorovstud");
        //        //Student chirkov = school.RegisterStudent("ярослав чирков", "chirkov@mail.ru", "chirkovstud");




        //        ////Экземпляры курсов
        //        //Course mathCourse = new Course("Математика", "Основы алгебры и геометрии");
        //        //Course musicCourse = new Course("Музыка", "История музыки и нотная грамота");
        //        //Course englishCourse = new Course("Английский", "Грамматика и разговорная практика");
        //        //Course logicCourse = new Course("Логика", "Основы формальной логики");
        //        //Course computerCourse = new Course("Информатика", "Программирование и алгоритмы");




        //        //Teacher geralt = new Teacher("геральт весемирович", "geralt@mail.ru", "холера");
        //        //Teacher severus = new Teacher("северус снейп", "severus@mail.ru", "лили поттер");
        //        //Teacher klichko = new Teacher("виталий кличко", "klichko@mail.ru", "alwaysrighti");
        //        //Teacher modnikova = new Teacher("татьяна модникова", "modnikova@mail.ru", "fashiondesigns");
        //        //Teacher danilsidorov = new Teacher("данил сидоров", "danilsidorov@mail.ru", "куда деваться");



        //        ////CHECKPOINT!!! Революция в обучении!
        //        ////Теперь я сам отвечаю на все вопросы в коде
        //        ////Которые сам себе оставляю
        //        ////Стараюсь формулировать вопросы четко, а не как в примере ниже:
        //        ///*
        //        // * Стало:
        //        //Здесь я хотел сказать, о методе доступа к private и public полям у экземпляров класса.
        //        //В случае, когда мы записываем(set) - мы работаем с private полем класса. Для защиты от
        //        //случайной порчи данных пользователем, используется свойство поля private.


        //        //// Например: список студентов курса.
        //        //    private List<Student> enrolledStudents = new List<Student>();
        //        //    public List<Student> EnrolledStudents
        //        //    {
        //        //        set { enrolledStudents = value; }
        //        //        get { return enrolledStudents; }
        //        //    }


        //        //Было:
        //        //Где записываем значение, присваеваем ,=   Обращаемся к свойству поля PassesBook
        //        //Где читаем информацию(ContaisKey) работаем напрямую с полем passesBook
        //        //Давай сформируем скилл!
        //        //И вот ещё в дополнение сюда же
        //        //*/

        //        ////CHECKPOINT!!!
        //        ///*0) Начать с GO + FOCUS
        //        // * 
        //        // * Разобрать вопросы

        //        //2)//!!!Разобраться, как конструктором заполнять организовав пользовательский ввод данных для Student.
        //        //3) Дальше следующие вопросы по принципу Революция в обучении! 
        //        //Теперь я сам отвечаю на все вопросы в коде, которые сам себе оставляю
        //        //4)Посмотреть ревью от ИИ
        //        //5)Посмотреть ревью от репетитора Данила
        //        //6)Продолжить отвечать на свои вопросы


        //        // */




        //        ///*
        //        // * Идея была такая. Тут я хочу заполнять CourseGroup, как это сделать правильно?
        //        // * Правильно ли вообще так делать? 
        //        // * 1.После проверки CheckPassword() получаю KVP user - роль-имя
        //        // * 2. user - имя сопоставляется со словарем CourseGroup
        //        // * 3.user - преподаватель попадает через switch в группу по своему предмету, где творит всякое.
        //        // * 
        //        //*/
        //        ///*Примеры как делать неправильно*/
        //        ////mathCourse.CourseGroup = [mathCourse.CourseName[mathCourse.TeacherName, mathCourse.CourseGroup]];

        //        ////Dictionary<string, List<string>> value = new Dictionary<string, List<string>> (mathCourse.TeacherName, mathCourse.CourseGroup );
        //        ////mathCourse.CourseGroup.Add(mathCourse.CourseName,value);


        //    //    while (!isExit)
        //    //    {
        //    //        menuSelectionIndex = 0;
        //    //        menuTopIndex = 2;
        //    //        Console.WriteLine("Добро пожаловать в онлайн академию");
        //    //        Console.WriteLine("Войдите в учетную запись, или зарегистрируйтесь");
        //    //        Console.WriteLine("1.Войти в учетную запись.");
        //    //        Console.WriteLine("2.Зарегистрировать новую учетную запись");

        //    //        while (true)
        //    //            switch (IsInRangeMenuSelection(menuTopIndex))
        //    //            {
        //    //                //1.Войти в учетную запись.
        //    //                case 1:
        //    //                    //проверяем пароль
        //    //                    while (true)
        //    //                    {
        //    //                        /*
        //    //                         TODO Добавить методы валидации 
        //    //                        1) Почты
        //    //                        2) Пароля
        //    //                        Использовать их для регистрации и авторизации
        //    //                         */

        //    //                        Console.Write("Введите логин(адрес электронной почты: ");
        //    //                        string email = Console.ReadLine();
        //    //                        Console.WriteLine();
        //    //                        Console.Write("Введите пароль: ");
        //    //                        string password = Console.ReadLine();

        //    //                        User loggedUser = school.LoginCheck(email, password);
        //    //                        if (loggedUser is Student student)
        //    //                        {
        //    //                            Console.WriteLine("Привет, студент");
        //    //                        }
        //    //                        else if (loggedUser is Teacher teacher)
        //    //                        {
        //    //                            Console.WriteLine("Привет учитель");
        //    //                        }
        //    //                    }
        //    //                //итак у нас есть user - роль и имя

        //    //                //switch (user.Key)
        //    //                //{



        //    //                //    //Словарь группы имя преподавателя(нужно или достаточно названия предмета?) -название предмета - список учеников
        //    //                //    case "student":
        //    //                //        break;


        //    //                //    case "teacher":
        //    //                //        //в user.value имя преподавателя
        //    //                //        //проверяем словарь ключ: имя препода  - значение: предмет
        //    //                //        // к.


        //    //                //        //CONTINUE. Нужно сделать словарь teacher - courseName 
        //    //                //        //и дальше раскидывать по меню курса
        //    //                //        //тут мы можем брать словарь passesBook
        //    //                //        //и открывать функционал каждому преподавателю,
        //    //                //        //согласно его прав доступа к курсу
        //    //                //        //switch (Console.ReadLine())
        //    //                //        //{
        //    //                //        //    case mathCourse.CourseName:

        //    //                //        //        break;
        //    //                //        //    case musicCourse.CourseName:

        //    //                //        //        break;
        //    //                //        //    case logicCourse.CourseName:
        //    //                //        //        break;
        //    //                //        //    case englishCourse.CourseName:
        //    //                //        //        break;
        //    //                //        //    case computerCourse.CourseName:
        //    //                //        //        break;
        //    //                //        //}


        //    //                //        break;

        //    //                //    default:
        //    //                //        break;
        //    //                //}
        //    //                //break;

        //    //                case 2:
        //    //                    //Registration(chirkov, school, ref idCounter);
        //    //                    break;
        //    //                default:
        //    //                    break;
        //    //            }



        //    //    }


        //    //}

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



        /*



    //    Метка 2 Мои последние мысли после возвращения и ревью
    //    * !!!Переосмысление структуры:
    //    * 
    //    * 
    //    * Класс Student должен хранить в себе
    //    * поля:
    //    * имя
    //    * почту
    //    * пароль
    //    * 
    //    * методы:
    //    * посмотреть оценки 1 предмет
    //    * посмотреть оценки все
    //    * записаться на курс
    //    * отчислиться с курса
    //    * 
    //    * Класс Teacher
    //    * Для учителя
    //    * 
    //    * ???поля:(совпадают c Student. ?Родительский класс?)
    //    * имя
    //    * почта
    //    * пароль
    //    * ???курс который ведет?
    //    * 
    //    * методы
    //    * выставить оценку
    //    * посмотреть оценки:
    //    * все оценки одного ученика
    //    * у всей группы все оценки.
    //    *                           HARD(оценки за последнюю неделю, оценки за месяц, за семестр).
    //    * среднюю успеваемость по предмету?
    //    * 
    //    * ???если преподаватель ведет несколько предметов, он отдельно логинится в каждый предмет? 
    //    * наверное это самый простой вариант. или можно сделать мультидоступ
    //    * 
    //    * 
    //    * Класс School
    //    * Школа - класс для администрирования работы онлайн курсов. 
    //    * Контроль работы преподавателей.
    //    * Управление активными курсами
    //    * Добавление новых курсов
    //    * Добавление преподавателей.
    //    * Зачисление студента. 
    //    * Чтобы успешно пройти регистрацию, почта студента должна находиться в базе школы(он оплатил/или успешно поступил)
    //    * 
    //    * ???
    //    * поля:
    //    * список курсов? или он в курсах?
    //    * пароли всех пользователей для логина
    //    * списки всех учеников
    //    * ???(почта зачисленных учеников)-где хранить
    //    * списки преподавателей
    //    * список курсов
    //    * свободные места на курсах
    //    * 
    //    * методы:
    //    * добавить преподавателя
    //    * добавить курс
    //    * ???изменить кол-во мест на курсе
    //    * Зачислить студента
    //    * 
    //    * 
    //    * 
    //    * Класс Courses
    //    * поля:
    //    * ???список курсов тут не нужен
    //    * ??? мы рассматриваем объект!
    //    * название курса
    //    * мест на курсе всего
    //    * студенты курса
    //    * преподаватель курса
    //    * 
    //    * ???При планировании структуры нужно думать крест на крест не дублируя?
    //    * имя препода у нас уже есть в Teachers - здесь его отдельно не дублируем
    //    * но, используем в связке Препод - название курса?
    //    * словарь Препод -Курс
    //    * словарь Курс - (Студент, список оценок)
    //    * 
    //    * методы:
    //    * ???добавить преподавателя - пересечение логики
    //    * с классом School - здесь преподаватель
    //    * это человек, который ведёт курс, 
    //    * а в School человек, который имеет доступ к расширенному функционалу программы
    //    * правильно ли дублировать?или тут разная логика?
    //    * 
    //    * 
    //    * 
    //    * Класс GradeList Список оценок. Работа с оценками, предметами, учениками
    //    * поля:
    //    * Словарь: Предмет-(ученик - список оценок)
    //    * 
    //    * методы: 
    //    * Добавить оценку
    //    * Посмотреть оценки студента по предмету
    //    * 
    //    * Checkpoint:
    //    * 0) Тикеты "Посмотри на метаните" посмотреть
    //    * 1) Прочитать структуру вслух
    //    * 2) Подумать над полями и методами для GradeList
    //    * 3) Сравнить с текущей структурой
    //    * 4) Посмотреть тикеты на тему реорганизации структуры
    //    * 5) Закинуть в ИИ структуру с вопросами по структуре
    //    * в т.ч. "Как лучше подходить к планированию структуры?"
    //    * принципы ООП?
    //    * 6)я как будто путаю понятия: класс и уровень доступа???
    //    * сравниваю свой текущий класс Student и из структуры.
    //    * 
    //    * 

    //    * 
    //    * Конструкторы.
    //    * Можно использовать несколько конструкторов, с разным кол-вом
    //    * аргументов.
    //    * В зависимости от ситуации будет подставляться соответствующий конструктор.
    //    * 
    //    * Метка 2
    //    * 
    //    * 
    //    * 
    //    * Примечание: и вот на каком этапе размышлений я сейчас
    //     */



        //    /*CHECKPOINT 8июля 2026
        //     * 1) Открыть вчерашнее ревью
        //     2) Читай код вслух. Когда доходишь до места, где видишь строку вместо объекта 
        //    — делай паузу и говори:
        //> *«Здесь я мог бы использовать объект.  Это сделало бы код чище
        //    и позволило бы мне не думать о том, как соединить данные, а просто работать с ними.»*

        //    Записывай эти места. Потом мы выберем одно из них и начнём рефакторинг.*/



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
