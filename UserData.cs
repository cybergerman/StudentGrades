namespace StudentGrades
{
    /// <summary>
    /// Пользовательские данные для регистрации. 
    /// </summary>
    public class UserData
    {

        /// <summary>
        /// Имя пользователя.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// email пользователя.
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Пароль пользователя.
        /// </summary>
        public string Password { get; }

        /// <summary>
        /// Пользовательский конструктор
        /// пользовательских данных.
        /// </summary>
        /// <param name="name">Имя пользователя.</param>
        /// <param name="email">email пользователя.</param>
        /// <param name="password">Пароль пользователя.</param>
        public UserData(string name, string email, string password)
        {
            Name = name;
            Email = email;
            Password = password;
        }
    }
}
