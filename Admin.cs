using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades
{
    /// <summary>
    /// Администратор школы
    /// </summary>
    public class Admin : User
    {
        public override UserRole Role => UserRole.Admin;
        public Admin(string name, string email, string password, int? id = null)
            : base(name, email, password, id)
        {
        }
    }
}
