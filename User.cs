using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrades_BACKUP;

namespace StudentGrades_BACKUP
{
    public class User
    {
        
        private static int nextId = 1;//Статический счетчик
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        //Создал виртуальное свойство, чтобы закрепить на практике
        //Подробнее в заметке "Наследование"
        //Предлагать выбор роли при создании конструктором?
        //set{role  = Console.Readline() 1 = student ; 2 = teacher
        public virtual string Role => "User";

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
