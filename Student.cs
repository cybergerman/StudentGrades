using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrades_BACKUP;

namespace StudentGrades_BACKUP
{
    public class Student : User
    {
        private int id = 0;
        private string name;
        private string email;
        //private dynamic int как работает dynamic?
        //???статические поля хранятся в классе(общак?), не статические в экземплярах?

        //Создал виртуальное свойство, чтобы закрепить на практике
        public override string Role => "student";
        private string password;
        //Конструктор с параметрами - передает их в базовый класс
        public Student(string name, string email, string password)
            :base(name,email,password)
        {
            // Если у Student есть свои поля, их можно инициализировать здесь
        }
        //список групп в которых студент учится
        public List<Group> Groups { get; set; } = new List<Group>();

        // Пустой конструктор (для совместимости, если нужен)
        public Student() : base() { }



        







    }
}
