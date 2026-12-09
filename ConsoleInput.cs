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
        /// Запрашиваем строку с возможностью отмены через 0.
        /// </summary>
        /// <param name="prompt">Приглашение к вводу.</param>
        /// <returns>Введённая строка или null, если ввод отменён.</returns>
        public static string AskText(string prompt)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                string input = Console.ReadLine();

                if (input == null)
                {
                    return null;
                }
                if (input.Trim() == "0")
                {
                    return null;
                }
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Недопустимое значение: строка не может быть пустой.");
            }
        }

        /// <summary>
        /// Запрос пользователя ввести email для регистрации.
        /// </summary>
        /// <returns>Email или null, если ввод прерван.</returns>
        public static string AskEmail()
        {
            while (true)
            {
                Console.WriteLine("Введите email в формате example@mail.ru (0 - отмена): ");
                string input = Console.ReadLine();

                if (input == null)
                {
                    return null;
                }

                if (input.Trim() == "0")
                {
                    return null;
                }

                string email = input.Trim();
                if (InputValidator.IsValidEmail(email))
                {
                    return email;
                }
                Console.WriteLine("Ошибка: неверный формат email.");
            }
        }

        /// <summary>
        /// Запрос пользователя ввести имя для регистрации.
        /// </summary>        
        public static string AskName()
        {
            while (true)
            {
                Console.WriteLine("Введите ваше имя в формате Иван Иванов (0 - отмена).");
                Console.WriteLine("Имя от 6 до 25 символов. Не используйте спецсимволы.");
                string input = Console.ReadLine();

                if (input == null)
                {
                    return null;
                }

                if (input.Trim() == "0")
                {
                    return null;
                }

                string name = input.Trim();
                if (InputValidator.IsValidName(name))
                {
                    return name;
                }
                Console.WriteLine("Ошибка: неверный формат имени.");
            }
        }

        /// <summary>
        /// Запрос пользователя установить пароль для регистрации.
        /// </summary>
        public static string AskPassword()
        {
            string password;
            do
            {
                Console.WriteLine("Установите пароль в формате 8-20 символов. Запрещены символы $ ? % ^ & * @ # (Escape - отмена)");
                password = GetHiddenPassword();
                if (password == null)
                {
                    return null;
                }

                if (!InputValidator.IsValidPassword(password))
                {
                    Console.WriteLine("Ошибка: пароль не соответствует требованиям. Попробуйте ещё раз.\n");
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

        /// <summary>
        /// Скрытый ввод пароля (символы заменяются на звездочки).
        /// </summary>
        /// <returns>Введённый пароль или null, если ввод прерван (Escape)</returns>
        public static string GetHiddenPassword()
        {
            string password = "";
            while (true)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    if (string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("Пароль не может быть пустым. Повторите ввод");
                        continue;
                    }
                    Console.WriteLine();
                    return password;
                }
                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    Console.WriteLine();
                    return null;
                }
                if (keyInfo.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        // Стираем символ в строке password
                        password = password.Substring(0, password.Length - 1);
                        // Стираем символ(*) на экране ввода
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (char.IsControl(keyInfo.KeyChar) && keyInfo.Key != ConsoleKey.Enter)
                {
                    continue;
                }
                password += keyInfo.KeyChar;
                Console.Write("*");
            }
        }

        /// <summary>
        /// Выбор специализаций для преподавателя
        /// </summary>
        /// <param name="availableSpecializations">Список зарегистрированных администратором специализаций</param>
        /// <returns>Выбранные преподавателем специализации из доступных в школе</returns>
        public static List<string> AskSpecializations(IReadOnlyList<string> availableSpecializations)
        {
            while (true)
            {
                Console.WriteLine("\nДоступные специализации");
                for (int i = 0; i < availableSpecializations.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {availableSpecializations[i]}");
                }

                Console.WriteLine("Введите номера специализаций через запятую (например: 1,2) или 0 для отмены");
                string input = Console.ReadLine();

                if (input == null || input.Trim() == "0")
                {
                    return null;
                }

                var selectedSpecs = new List<string>();

                // Разбиваем строку по запятой
                var parts = input.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                bool hasError = false;

                foreach (var part in parts)
                {
                    if (int.TryParse(part.Trim(), out int index))
                    {
                        if (index >= 1 && index <= availableSpecializations.Count)
                        {
                            string spec = availableSpecializations[index - 1];
                            //Проверка на дубликат перед добавлением в список
                            if (!selectedSpecs.Contains(spec))
                            {
                                selectedSpecs.Add(spec);
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка: номера {index} не существует (ожидается от 1 до {availableSpecializations.Count}).");
                            hasError = true;
                            break;
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Ошибка: '{part}' не является числом.");
                        hasError = true;
                        break;
                    }

                }

                if (hasError)
                {
                    MenuHelper.Pause("Нажмите любую клавишу, чтобы попробовать снова...");
                    continue;
                }

                if (selectedSpecs.Count == 0)
                {
                    Console.WriteLine("Вы не выбрали ни одной специализации.");
                    MenuHelper.Pause("Нажмите любую клавишу, чтобы попробовать снова...");
                    continue;
                }

                return selectedSpecs;
            }
        }
    }
}