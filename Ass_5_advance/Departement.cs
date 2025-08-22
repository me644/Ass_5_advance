using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass_5_advance
{
    internal class Departement
    {
        public Departement(string department_name, int ddepartment_id)
        {
            Department_name = department_name;
            Ddepartment_id = ddepartment_id;

            Staff = new List<Employee>();
        }

        public string Department_name {  get; set; }
        public int Ddepartment_id { get; set; }

      public  List<Employee> Staff {  get; set; }


        public void Add_Staff(Employee E)
        {

            Staff.Add(E);

            E.EmployeeLayOff += this.Remove;



        }

        public void Remove(Object? employee, EmployeeLayOffEventArgs eL)
        {
            Employee employee1 = employee as Employee;

            Console.WriteLine($"  employe that has id =>{employee1.EmployeeID}  is removed as his {eL.l}");
           Staff.Remove(employee1);
        }













    }
}
