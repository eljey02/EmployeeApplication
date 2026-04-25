using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApplication
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }

        public Employee(int id, string fname, string lname, string position)
        {
            this.EmployeeID = id;
            this.FirstName = fname;
            this.LastName = lname;
            this.Position = position;
        }

        public Employee(int id, string fname, string lname)
            : this(id, fname, lname, "Staff") { }
    }
}

