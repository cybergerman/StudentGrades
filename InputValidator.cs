using System;
namespace StudentGrades
{
    /// <summary>
    /// Валидация введённых пользовательских данных.
    /// </summary>
    static class InputValidator
    {    
        /// <summary>
        /// Валидация имени: допустимая длина, 
        /// запрещенные символы, пустая строка.
        /// </summary>
        /// <param name="name">Имя пользователя</param>
        /// <returns>Результат валидации имени</returns>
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
            
            foreach (char c in name)
            {
                // разрешенные символы: только буквы, пробелы, дефис, апостроф
                bool isAllowed = char.IsLetter(c) || c == ' ' || c == '-' || c == '\'';
                if (!isAllowed)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Валидация email: пустая строка, наличие '.' и '@'
        /// </summary>
        /// <param name="email">Почта пользователя</param>
        /// <returns>Результат валидации email</returns>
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
        /// <summary>
        /// Валидация пароля: пустая строка,
        /// допустимая длина, запрещенные символы.
        /// </summary>
        /// <param name="password">Пароль пользователя</param>
        /// <returns>Результат валидации пароля</returns>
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
            //Если найден хотя бы один запрещённый символ (индекс >= 0) — ошибка
            if (password.IndexOfAny(invalidChars) >= 0)
            {
                return false;
            }
            return true;
        }
    }
}
