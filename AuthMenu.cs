using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades
{
    /// <summary>
    /// Меню логин и регистрация.
    /// </summary>
    internal class AuthMenu
    {
        private readonly School _school;

        public AuthMenu(School school)
        {
            _school = school;
        }

        /// <summary>
        /// Вход по email и паролю.
        /// </summary>
        /// <returns>Авторизованный пользователь или null, если </returns>
        public User ShowLogin()
        {
            Console.Clear();
            Console.WriteLine("---ВХОД---");

            Console.Write("Email: ");
            string email = ConsoleInput.GetNonEmptyString();
            if (email == null)
            {
                return null;
            }

            Console.Write("Пароль: ");
            string password = ConsoleInput.GetHiddenPassword();
            if (password == null)
            {
                return null;
            }

            User user = _school.Authenticate(email, password);
            if (user == null)
            {
                Console.WriteLine("\nОшибка: неверный email или пароль");
                Console.WriteLine("Нажмите любую клавишу для возврата...");
                Console.ReadKey();
                return null;
            }

            return user;
        }

        /// <summary>
        /// Регистрация нового пользователя.
        /// </summary>
        public void ShowRegister()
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
                        _school.RegisterTeacher(registrationData.Name, registrationData.Email, registrationData.Password, new List<string>());
                        DataStorage.Save(_school);
                        Console.WriteLine("\n Преподаватель успешно зарегистрирован!");
                        Console.WriteLine("Обратите внимание: для получения доступа к группам обратитесь к Администратору для подтверждения ваших специализаций.");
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
    }
}