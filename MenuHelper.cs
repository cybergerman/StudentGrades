using System;
using System.Collections.Generic;

namespace StudentGrades
{
    /// <summary>
    /// Вывод нумерованных списков и выбор элемента из списка.
    /// </summary>
    internal static class MenuHelper
    {
        /// <summary>
        /// Выводит нумерованный список элементов.
        /// </summary>
        /// <typeparam name="T">Тип элементов списка</typeparam>
        /// <param name="items">Элементы для вывода</param>
        /// <param name="formatter">Функция превращения элемента в строку</param>
        public static void PrintList<T>(IReadOnlyList<T> items, Func<T, string> formatter)
        {
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {formatter(items[i])}");
            }
        }

        /// <summary>
        /// Выводит список, запрашивает выбор и возвращает выбранный элемент.
        /// </summary>
        /// <typeparam name="T">Тип элементов списка</typeparam>
        /// <param name="items">Элементы для вывода и выбора. Если список пуст возвращает null</param>
        /// <param name="formatter">Функция превращения элемента в строку</param>
        /// <param name="prompt">Приглашение к вводу. По умолчанию: "Выберите пункт"</param>
        /// <returns>Выбранный элемент или null, если пользователь отменил выбор.</returns>
        public static T SelectFromList<T>(IReadOnlyList<T> items, Func<T, string> formatter, string prompt = "Выберите пункт") where T : class
        {
            if (items == null || items.Count == 0)
            {
                return null;
            }

            PrintList(items, formatter);

            int? choice = ConsoleInput.ReadMenuChoice(items.Count, 1, prompt);
            if (choice == null || choice == 0)
            {
                return null;
            }
            return items[choice.Value - 1];
        }

        /// <summary>
        /// Выводит подсказку и ждёт нажатия любой клавиши
        /// </summary>
        /// <param name="message">Сообщение с подсказкой</param>
        public static void Pause(string message = "Нажмите любую клавишу...")
        {
            Console.WriteLine(message);
            Console.ReadKey();
        }
    }
}
