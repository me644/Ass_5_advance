using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass_5_advance
{
    internal class SalesPerson : Employee
    {

        public int AchievedTarget { get; set; }


        public SalesPerson(int acheived, int id, DateTime D) : base(id, D)
        {

            AchievedTarget = acheived;

        }
        public bool CheckTarget(int Quota)
        {

           

            if (AchievedTarget < Quota)
            {
                EndOfYearOperation();
                return false;
            }
            return true;

        }
        public void iss()
        {

                   

        }


    }
}
