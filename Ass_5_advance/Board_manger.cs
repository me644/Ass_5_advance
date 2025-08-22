using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass_5_advance
{
    internal class Board_manger:Employee
    {

        public Board_manger( int id, DateTime D) : base(id, D)
        {

           

        }

        public void Resign()
        {
           
             EndOfYearOperation();


        }


    }
}
