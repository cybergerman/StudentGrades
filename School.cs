using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrades_BACKUP;

namespace StudentGrades_BACKUP
{
    public class School
    {
        /* Это мой основной класс, здесь будут храниться
         * 
         * 1) список всех курсов
         * Раньше я думал строкам:
         * private List<string> courses = new List<string>() { "информатика", "английский", "логика", "математика", "музыка" };
         * Теперь:
         * Как мне теперь заполнить этот список?
         * private List<Course> courses = new List<Course>();
         * Как раньше перечисляя названия курсов?
         * Можно попробовать, но с другим синтаксисом,
         * вроде mathcourse,musiccourse
         * Я хочу поместить объекты в структуру.
         * Я хочу предзаполнить структуру объектов
         * по типу 
         * private List<string> courses = new List<string>() { "информатика", "английский", "логика", "математика", "музыка" };
         * только объектами. Как мне это сделать?
         * А потом я хочу организовать пользовательский ввод,
         * чтобы можно было добавлять новые курсы и редактировать старые. 
         * 2)
         * 
         * 
         */

        //Список студентов
        private List<Student> students { get; set; } = new List<Student>();


        //email -> User
        //Пароли зарегистрированных пользователей хранятся здесь
        private Dictionary<string, User> usersByEmail { get; set; } = new Dictionary<string, User>();

        //Список всех Course

        public Dictionary<string, Course> Courses { get; set; } = new Dictionary<string, Course>();
        
        //Подскажи правильный синтаксис для предзаполнения структуры объектов
        //Вообще правильно ли, что я пытаюсь в private поле сразу писать значения?
        //#инсайт Задавай себе как можно больше вопросов. Крути под разными углами, думай.
        //Это работает, решения приходят в процессе постановки грамотных вопросов. !
        /*В чем разница между этими записями:
         *1) private string role = "teacher";
         *2) private List<Course> courses = new List<Course>()
        {
            Course mathCourse, 
        };
        то есть в первом случае мы заполнили private поле сразу 
        что мешает нам сделать так же во втором случае, кроме неверного синтаксиса?
        как работает new - оно используется при создании структур и экземпляров?
         * 
         
         */


        private List<Teacher> teachers = new List<Teacher>();

        /*Нужен ли каждому курсу список всех преподавателей?
         * однозначно нет - убираем в School
         * 
         * Продолжая размышлять на тему 1 препод - 1 предмет.
         * В реальной системе один и тот же предмет ведут несколько преподавателей
         * может быть несколько групп по математике, английскому, каждому предмету.
         * В классе School можно сделать такую структуру:
         * Предмет: математика, Преподаватели: 1, 2
        чтобы школа могла администрировать.
        -преподаватель заболел. - кем заменить?
        открыл структуру и посмотрел.
        это должен быть словарь Dictionary<Course, Teacher>
        */
        public List<Teacher> Teachers
        {
            get { return teachers; }
        }

        public List<Group> Groups { get; set; } = new List<Group>();

        private GradeList gradeList = new GradeList();


        





        public Student RegisterStudent()
        {

            string name;
            string email;
            string password;
            string input;


            while (true)
            {
                Console.WriteLine("Регистрация нового студента");


                do
                {
                    Console.WriteLine("Введите адрес электронной почты");
                    Console.WriteLine("В формате example@mail.ru");
                    email = Console.ReadLine();

                    if (usersByEmail.ContainsKey(email))
                    {
                        Console.WriteLine("Этот адрес уже используется в системе");
                        Console.WriteLine("1.Ввести другой адрес");
                        Console.WriteLine("2. Прервать регистрацию");
                        /*input = Console.Readline();
                         * switch(input)
                         * case '1': break;
                         * case '2': return null;
                         */

                        input = Console.ReadLine();

                        switch (input)
                        {
                            case "1": break;
                            case "2": return null;
                            default:
                                {
                                    Console.WriteLine("Неверный ввод");
                                    break;
                                }
                        } while (!Program.IsValidInput(email)) ;

                        do
                        {
                            Console.WriteLine("Введите своё имя в формате: Иван Иванов");
                            Console.WriteLine("Имя от 6 до 20 символов. Не используйте спецсимволы");
                            name = Console.ReadLine();

                        } while (!Program.IsValidInput(name));

                        do
                        {
                            Console.WriteLine("Установите пароль в формате:");
                            Console.WriteLine("8-16 символов, не используйте @?$#%^&*");
                            password = Console.ReadLine();


                        } while (!Program.IsValidInput(password));

                        Student newStudent = new Student(name, email, password);
                        students.Add(newStudent);
                        usersByEmail[email] = newStudent;
                        return newStudent;

                    }



                } while (true);
            }
        }


        public Student RegisterStudent(string name, string email, string password)
        {
            if (usersByEmail.ContainsKey(email))
            {
                Console.WriteLine("Этот адрес уже используется в системе");
                return null;
            }

            Student newStudent = new Student(name, email, password);
            students.Add(newStudent);
            usersByEmail[email] = newStudent;
            return newStudent;

        }

        public Teacher RegisterTeacher(string name, string email, string password)
        {
            if (usersByEmail.ContainsKey(email))
            {
                Console.WriteLine("Преподаватель с таким email уже существует");
                return null;
            }
            Teacher newTeacher = new Teacher(name, email, password);
            teachers.Add(newTeacher);
            usersByEmail[email] = newTeacher;
            return newTeacher;
        }

        public Teacher RegisterTeacher()
        {
            Console.WriteLine("Регистрация нового преподавателя");

            string name;
            string email;
            string password;

            // Сначала ввод и проверка email, не мучаем пользователя
            do
            {
                Console.Write("Email: ");
                email = Console.ReadLine();
            } while (!Program.IsValidEmail(email));

            // Проверка на существование
            if (usersByEmail.ContainsKey(email))
            {
                Console.WriteLine("Пользователь с таким email уже существует");
                return null;
            }


            do
            {
                Console.Write("Имя: ");
                name = Console.ReadLine();
            } while (!Program.IsValidName(name));



            do
            {
                Console.Write("Пароль: ");
                { password = Console.ReadLine(); }
            } while (!Program.IsValidPassword(password));

            Teacher newTeacher = new Teacher(name, email, password);
            teachers.Add(newTeacher);
            usersByEmail.Add(email, newTeacher);

            Console.WriteLine("Регистрация успешно завершена!");
            return newTeacher;
        }





        /*
        1) Берём пользователя
        2) Проверяем пароль и почту в usersByEmail
        как мы будем это делать:
        -пользователь вводит логин и пароль
        -мы проверяем в usersByEmail - если логин и пароль совпадают: авторизация успешна, возвращаем true и роль
        -если авторизация не проходит
        --какие могут быть причины? 
        ---а) пользователь не зарегистрирован
        ---б) неверный пароль/логин
        --Что мы можем предложить?
        ---а) повторный ввод
        ---б) восстановление пароля через почту
        ---в) регистрация нового пользователя
        ---г) выход

        3) нужно вспомнить, как получаем роль.
         */
        public User LoginCheck(string email, string password)
        {
            if (usersByEmail.TryGetValue(email, out User user))
            {
                if (user.Password == password)
                {
                    return user;
                }
                else
                {
                    Console.WriteLine("Неверный пароль");
                }
            }
            else
            {
                Console.WriteLine("Пользователь не найден");
            }
            return null;
        }

        public void AddGrade(Student student, Group group, int grade)
        {
            gradeList.AddGrade(student, group, grade);
        }

        public List<int> GetGrades(Student student, Group group)
        {
            return gradeList.GetGrades(student, group);
        }

        //public KeyValuePair<string, string> CheckPassword(Dictionary<string, Dictionary<string, string>> PassesBook)
        //{
        //    string role = "";
        //    string name;
        //    string password;
        //    bool isExit;
        //    bool isSuccess;
        //    Console.WriteLine("Выберите роль");
        //    Console.WriteLine("1. Студент");
        //    Console.WriteLine("2. Преподаватель");
        //    while (true)
        //    {
        //        string input = Console.ReadLine();
        //        if (input == "1")
        //        {
        //            role = "student";

        //            break;
        //        }
        //        else if (input == "2")
        //        {
        //            role = "teacher";
        //            break;
        //        }
        //        else
        //        {
        //            Console.WriteLine("Неверный ввод");
        //        }
        //    }

        //    while (true)
        //    {
        //        Console.WriteLine("Введите имя и фамилию");
        //        //Добавить Tolower везде где ввод
        //        name = Console.ReadLine().ToLower();
        //        Console.WriteLine("Введите пароль");
        //        password = Console.ReadLine();

        //        if (/*passesBook.ContainsKey(role) && */passesBook[role].ContainsKey(name))
        //        {
        //            if (password == passesBook[role][name])
        //            {
        //                //Роль, имя.
        //                //Возвращаем пару роль и имя
        //                //для работы с меню
        //                //и получения разного уровня доступа

        //                return new KeyValuePair<string, string>(role, name);
        //            }
        //            else
        //            {
        //                int menuTopIndex = 3;
        //                Console.WriteLine("Неверный пароль");
        //                Console.WriteLine("1. Ввести пароль повторно");
        //                Console.WriteLine("2. Восстановить пароль по почте");
        //                Console.WriteLine("3. Выход");
        //                switch (Program.IsInRangeMenuSelection(menuTopIndex))
        //                {
        //                    case 1:

        //                        break;
        //                    case 2:
        //                        Console.WriteLine("Введите почту для восстановления пароля");
        //                        break;
        //                    case 3:
        //                        return new KeyValuePair<string, string>(null, null);

        //                }

        //            }
        //        }
        //        else
        //        {
        //            int menuTopIndex = 4;

        //            Console.WriteLine("Пользователь с таким именем не найден");
        //            Console.WriteLine("Неверный пароль");
        //            Console.WriteLine("1. Ввести пароль повторно");
        //            Console.WriteLine("2. Восстановить пароль по почте");
        //            Console.WriteLine("3. Зарегистрировать нового пользователя");
        //            Console.WriteLine("4. Выход");
        //            switch (Program.IsInRangeMenuSelection(menuTopIndex))
        //            {
        //                case 1:
        //                    break;
        //                case 2:
        //                    Console.WriteLine("Введите почту для восстановления пароля");
        //                    break;
        //                case 3:
        //                    break;
        //                case 4:
        //                    return new KeyValuePair<string, string>(null, null);

        //            }
        //            //return new KeyValuePair<string, string>(null, null);
        //        }


    }
}


