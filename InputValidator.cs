using System;
namespace StudentGrades
{
    static class InputValidator
    {        
        public static int ReadMenuChoice(int menuTopIndex)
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
        /// Запрос ввода до тех пор, пока строка не пустая
        /// </summary>
        /// <returns>Введённая пользователем строка</returns>
        public static string GetNonEmptyString()
        {
            bool isSuccess = false;
            string input = "";
            while (!isSuccess)
            {
                input = Console.ReadLine();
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

        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }
            if (name.Length < 6 || name.Length > 25)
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
            char[] invalidChars = { '$', '?', '%', '^', '&', '*', '@', '#' };
            if (password.IndexOfAny(invalidChars) >= 0)
            {
                return false;
            }
            return true;
        }
    }
}
