namespace StudentGrades
{
    /// <summary>
    /// Пользователь по умолчанию. 
    /// </summary>
    public class User
    {
        //Статический счетчик
        private static int _nextId = 1;

        /// <summary>
        /// Идентификационный номер пользователя.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Имя пользователя.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// email пользователя.
        /// </summary>
        public string Email { get; private set; }

        /// <summary>
        /// Пароль пользователя.
        /// </summary>
        public string Password { get; private set; }

        /// <summary>
        /// Роль пользователя.
        /// </summary>
        public virtual UserRole Role => UserRole.User;

        /// <summary>
        /// Пользовательский конструктор класса User.
        /// </summary>
        /// <param name="name">Имя пользователя.</param>
        /// <param name="email">email пользователя.</param>
        /// <param name="password">Пароль пользователя.</param>
        public User(string name, string email, string password, int? id = null)
        {
            if (id.HasValue)
            {
                Id = id.Value;
                if (_nextId <= Id)
                {
                    _nextId = Id + 1;
                }                
            }
            else
            {
                Id = _nextId++;
            }

                Name = name;
            Email = email;
            Password = password;
        }
    }
}
