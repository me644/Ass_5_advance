namespace Ass_5_advance
{


    enum NOW
    {
        SUNDAY,
        MONDAY, TUESDAY,
    }
    internal class Program
    {
        static void Main(string[] args)
        {







            /// i make invoke in EndYearOpeation i am not use the OnEmployeeLayOff()  



            #region ASS_5 note i make the inovke of all event  in methode EndYearOpeation()

            Departement D1 = new Departement("Marketing", 10011);




            Employee e1 = new Employee(0012, new DateTime(1962, 5, 22));
            SalesPerson s = new SalesPerson(10, 1222, new DateTime(1962, 5, 22));
            Board_manger b = new Board_manger(11111111, new DateTime(1962, 5, 22));

            D1.Add_Staff(s);
            D1.Add_Staff(e1);
            D1.Add_Staff(b);

            s.CheckTarget(10);
            b.Resign();
            e1.EndOfYearOperation();



            foreach (Employee e in D1.Staff)
            {
                Console.WriteLine(e);
            } 
            #endregion
        }
    }
}
