namespace StudentGrades
{
    public class User
    {

        private static int nextId = 1;//Статический счетчик
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Email { get; private set; }
        public string Password { get; private set; }
        //Создал виртуальное свойство, чтобы закрепить на практике
        //Подробнее в заметке "Наследование"

        public virtual UserRole Role => UserRole.User;

        //Конструктор для нового пользователя
        public User(string name, string email, string password)
        {
            Id = nextId++;
            Name = name;
            Email = email;
            Password = password;
        }

        //Пустой конструктор
        public User() { }
    }
}
