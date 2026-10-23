namespace StudentGrades
{
    public class User
    {
        //Статический счетчик
        private static int _nextId = 1;
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Email { get; private set; }
        public string Password { get; private set; }

        public virtual UserRole Role => UserRole.User;

        public User(string name, string email, string password)
        {
            Id = _nextId++;
            Name = name;
            Email = email;
            Password = password;
        }
    }
}
