using System;
using System.Collections.Generic;

namespace StudentGrades
{
    /// <summary>
    /// Методы работы с пользовательским вводом.
    /// </summary>
    internal static class ConsoleInput
    {
        /// <summary>
        /// Запрашивает у пользователя число: пункт меню в диапазоне 1 - menuTopIndex
        /// </summary>
        /// <param name="menuTopIndex">Верхняя граница меню (включительно).</param>
        /// <returns>Выбранный пункт меню или null, если ввод был прерван. </returns>
        public static int? ReadMenuChoice(int menuTopIndex)
        {
            int menuSelectionIndex;
            while (true)
            {
                Console.WriteLine($"Выберите пункт меню от 1 до {menuTopIndex} включительно ");
                string input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }
                if (int.TryParse(input, out menuSelectionIndex))
                {
                    if (menuSelectionIndex >= 1 && menuSelectionIndex <= menuTopIndex)
                    {
                        return menuSelectionIndex;
                    }
                    else
                    {
                        Console.WriteLine("Неверный ввод. Число вне диапазона.");
                    }
                }
                else
                {
                    Console.WriteLine("Неверный ввод. Введите число.");
                }
            }
        }

        /// <summary>
        /// Запрос ввода до тех пор, пока строка пустая.
        /// </summary>
        /// <returns>Введённая строка, или null если ввод прерван.</returns>
        public static string GetNonEmptyString()
        {
            bool isSuccess = false;
            string input = "";
            while (!isSuccess)
            {
                input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }
                if (!string.IsNullOrWhiteSpace(input))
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
        /// Запрос пользователя ввести email для регистрации.
        /// </summary>
        /// <param name="usersByEmail">Словарь email - пользователь
        /// для проверки дубликатов.</param>  
        /// <returns>Email или null, если ввод прерван.</returns>
        public static string AskEmail(IReadOnlyDictionary<string, User> usersByEmail)
        {
            string email, input;
            do
            {
                Console.WriteLine("Введите адрес электронной почты в формате example@mail.ru");
                input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }
                email = input.Trim();
                while (usersByEmail.ContainsKey(email))
                {
                    Console.WriteLine("Этот адрес уже используется в системе");
                    Console.WriteLine("1. Ввести другой email");
                    Console.WriteLine("2. Прервать регистрацию");
                    input = Console.ReadLine();
                    if (input == null)
                    {
                        return null;
                    }
                    switch (input)
                    {
                        case "1":
                            Console.WriteLine("Введите email");
                            input = Console.ReadLine();
                            if (input == null)
                            {
                                return null;
                            }
                            email = input.Trim();
                            break;
                        case "2":
                            return null;
                        default:
                            Console.WriteLine("Неверный ввод");
                            break;
                    }
                }

            }
            while (!InputValidator.IsValidEmail(email));

            return email;
        }

        /// <summary>
        /// Запрос пользователя ввести имя для регистрации.
        /// </summary>        
        public static string AskName()
        {
            string name;
            do
            {
                Console.WriteLine("Введите своё имя в формате: Иван Иванов.");
                Console.WriteLine("Имя от 6 до 25 символов. Не используйте спецсимволы.");
                name = Console.ReadLine();
                if (name == null)
                {
                    return null;
                }
            } while (!InputValidator.IsValidName(name));

            return name;
        }

        /// <summary>
        /// Запрос пользователя установить пароль для регистрации.
        /// </summary>
        public static string AskPassword()
        {
            string password;
            do
            {
                Console.WriteLine("Установите пароль в формате 8-20 символов. Запрещены символы $ ? % ^ & * @ #");
                password = Console.ReadLine();
                if (password == null)
                {
                    return null;
                }
            } while (!InputValidator.IsValidPassword(password));
            return password;
        }

        /// <summary>
        /// Запрос регистрационных пользовательских данных в одном методе.
        /// </summary>
        /// <returns>Данные пользователя или null, если ввод прерван.</returns>
        public static UserData AskUserData(IReadOnlyDictionary<string, User> usersByEmail)
        {
            string email = AskEmail(usersByEmail);
            if (email == null)
            {
                return null;
            }
            string name = AskName();
            if (name == null)
            {
                return null;
            }
            string password = AskPassword();
            if (password == null)
            {
                return null;
            }
            return new UserData(name, email, password);
        }


    }
}
