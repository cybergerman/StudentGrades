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
        public static int? ReadMenuChoice(int menuTopIndex, int menuLowIndex = 1, string prompt = "Выберите пункт меню")
        {
            int menuSelectionIndex;
            while (true)
            {
                if (menuLowIndex == menuTopIndex)
                {
                    Console.WriteLine($"{prompt} (нажмите {menuTopIndex} для выбора, 0 - выход): ");
                }
                else
                {
                    Console.WriteLine($"{prompt} от {menuLowIndex} до {menuTopIndex} включительно(0 - выход): ");
                }

                string input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }
                if (int.TryParse(input, out menuSelectionIndex))
                {
                    if (menuSelectionIndex == 0)
                    {
                        return 0;
                    }
                    if (menuSelectionIndex >= menuLowIndex && menuSelectionIndex <= menuTopIndex)
                    {
                        return menuSelectionIndex;
                    }
                    else
                    {
                        Console.WriteLine($"Неверный ввод. Число вне диапазона (ожидается от {menuLowIndex} до {menuTopIndex})");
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
            while (true)
            {
                string input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }
                Console.WriteLine("Недопустимое значение");
            }
        }

        /// <summary>
        /// Запрос пользователя ввести email для регистрации.
        /// </summary>
        /// <returns>Email или null, если ввод прерван.</returns>
        public static string AskEmail()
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
                name = name.Trim();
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
        public static UserData AskUserData()
        {
            string email = AskEmail();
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
