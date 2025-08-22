using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Ass_5_advance
{

    enum LayOffCause
    {
        vaction_grater_zero,

        age_grater_60,

        notacheive_target,

        Resign


    }


    class EmployeeLayOffEventArgs : EventArgs{

     public   LayOffCause l {  get; set; }

    }
    internal class Employee
    {


 public event EventHandler<EmployeeLayOffEventArgs> EmployeeLayOff;
        

        //protected virtual void OnEmployeeLayOff  (EmployeeLayOffEventArgs e)

        //{
        //   // EmployeeLayOff(this, e);

        //}


        public int EmployeeID { get; set; }


        public Employee(int id,DateTime date)
        {


            EmployeeID = id;
          BirthDate = date;
            vactionStock = 2;
        }
        private int vactionStock;
        private int ageStock;
        public DateTime BirthDate
        {
            //  i assume no need to get;

            
            set { ageStock = DateTime.Now.Year - value.Year;
            }
        }
        public int VacationStock
        {
            //  i assume no need to get;   
            set
            {
                vactionStock = value;
                
                    }
        }


        // we have strucnt TimeSpacn convert the date to unit of ticks and store in it so can make
        // (2024, 12, 13)&&(2025, 2, 13);  if make Timspan t=new(sec-fir) so inclusive DAYS  so has
        // attribute Days that make  int Days=resut/per_day so
        public bool RequestVacation(DateTime From, DateTime To)
        {


            //  vactionStock = vactionStock - (From.Day - To.Day);

            if (From.Year == To.Year && (To.Day - From.Day) >=1)
            {

                vactionStock = vactionStock - (To - From).Days;
                    
                return true;
            }

            return false;
             

        }

        public   void EndOfYearOperation()
        {
           if(this is Board_manger)
            {
                EmployeeLayOff.Invoke(this, new EmployeeLayOffEventArgs() { l = LayOffCause.Resign });


            }

            else if (this is SalesPerson)
            {

                EmployeeLayOff.Invoke(this, new EmployeeLayOffEventArgs() { l = LayOffCause.vaction_grater_zero });
                
                

            }
            else if (vactionStock < 0)
            {

                EmployeeLayOff.Invoke(this, new EmployeeLayOffEventArgs() { l = LayOffCause.vaction_grater_zero });
            }
            else if (ageStock > 60)
            {

                EmployeeLayOff.Invoke(this, new EmployeeLayOffEventArgs() { l = LayOffCause.age_grater_60 });

            }
        }

        public override string ToString()
        {
            return $"{this.EmployeeID}";
        }






    }

}
