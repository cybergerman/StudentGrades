namespace StudentGrades
{
    public class UserData
    {
        public string Name { get; }
        public string Email { get; }
        public string Password { get; }

        public UserData(string name, string email, string password)
        {
            Name = name;
            Email = email;
            Password = password;
        }
    }
}
