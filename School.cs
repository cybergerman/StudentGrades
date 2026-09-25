using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrades;

namespace StudentGrades
{
    public class School
    {


        //Список студентов
        private List<Student> students { get; set; } = new List<Student>();


        //email -> User
        //Пароли зарегистрированных пользователей хранятся здесь
        private Dictionary<string, User> usersByEmail { get; set; } = new Dictionary<string, User>();

        //Список всех Course

        public Dictionary<string, Course> Courses { get; set; } = new Dictionary<string, Course>();




        private List<Teacher> teachers = new List<Teacher>();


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


                        input = Console.ReadLine();

                        switch (input)
                        {
                            case "1": break; //проблема здесь, 1. ввод email нужно поместить в цикл. 2. после каждого ввода проверка ContainsKey(email) 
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
        как я прочитал этот метод:
        Публичный метод , тип возвращаемого значения User
        В качестве аргументов метод принимает в себя строку email и строку password.
        Как я недавно осознал: мы можем работать с полями класса внутри методов этого класса, 
        даже не передавая их как аргумент - а напрямую!
        Поэтому здесь мы берем поле метода School словарь usersByEmail и с помощью метода 
        TryGetValue завернутого в if пытаемся получить значение email. 
        В случае успеха возвращаем экземпляр класса User(который соответствует email (и далее проверим на password, но как будто можно в будущем упростить этот метод. пока работает , не трогаем) и проверка true. 
        Мы проваливаемся в следующую проверку. Где сравниваем пароль из переданного аргумента с полем user.Password(сопоставляем email, получаем пароль пользователя, сравниваем) 
        В случае успеха - возвращаем экземпляр класса user и завершаем метод. Иначе возвращаем null*/
        /// <summary>
        /// Проверяет email и password пользователя
        /// <para>Подробнее о null: <see href="obsidian://open?vault=OnePiece&amp;file=20%20-%20TheWay/Null%20-%20%D1%87%D1%82%D0%BE%20%D1%8D%D1%82%D0%BE%20%D0%B8%20%D0%BA%D0%B0%D0%BA%20%D1%81%20%D0%BD%D0%B8%D0%BC%20%D1%80%D0%B0%D0%B1%D0%BE%D1%82%D0%B0%D1%82%D1%8C">заметка "null"</see></para>
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public User Authenticate(string email, string password)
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




    }
}


