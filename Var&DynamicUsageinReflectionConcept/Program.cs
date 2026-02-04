using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Var_DynamicUsageinReflectionConcept
{
    //Write a program to understand other data types in real time?
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal dec = 389.5m;
            bool isCSharpFun = true;//bool is a datatype ,it will store True/False.
            bool isFishTasty = false;//bool  dataype default value is Flase.
            //Datetime is one datatype .it will store  the dateand time .
            DateTime today = DateTime.Now;//DateTime.Now is generate the today date and time of the system..
            DateTime todayWorldDate = DateTime.UtcNow;//UtcNow will give world universal time.
                                                      //Guid is also one datatype it will generte one random number in c#.
                                                      //it is not duplicate.each and everytime it will give unique one.
            Guid obj = Guid.NewGuid();
            //var will deside the type at compiletime .if you assign int value to the variable,it will change to int at compiletime.
            //Based on data you are assiging to the variable,it will change to respective datatype at compiletime.
            //if you don't know what type of data we are storing into the varibale we can use var.
            var a = 'f';
            var b = "test";
            var c = 30.67d;
            var d = false;//var we can also called implicit typed variable.
            var e = 54544;//var is also called implicit type variable.must and stood we need to assign the value
                          // var a;//if you are not assign the value to thae var,it will throw compiletie error.
                          //e="45";
                          // Dynamic variables
            dynamic val1 = "test";
            val1 = 3234;
            // Get the actual type of dynamic variables Using GetType() method
            Console.WriteLine("Get the actual type of val1: {0}", val1.GetType().ToString());
            // Display the type
            Console.WriteLine("Type of 'a' is : {0} ", a.GetType());
            Console.WriteLine("I{0} am{1} printing{2} data", "a", "b", "c");//we called this process is string interpolation.
            //(or)
            string a1 = "a";
            string b1 = "b";
            string c1 = "c";
            Console.WriteLine("I" + a1 + " am" + " printing" + b1 + " data" + c1);
            Console.WriteLine(e);
            Console.WriteLine("New Guid is " + obj.ToString());//.Tostring() will change the existing datatype to StringFormat
            // DateTime date1 = new DateTime(2015, 12, 25);
            // Console.WriteLine(date1.ToString()); // 12/25/2015 12:00:00 AM
            Console.WriteLine(dec);
            Console.WriteLine(isCSharpFun); // Outputs True
            Console.WriteLine(isFishTasty); // Outputs False
            Console.WriteLine(today);
            Console.ReadLine();
        }
    }
}
/*output
Get the actual type of val1: System.Int32
Type of 'a' is : System.Char
Ia amb printingc data
Iaamprintingbdatac
54544
New Guid is 025f8041-9bfe-46aa-a5b2-ca874b1647ee
389.5
True
False
04-02-2026 09:01:06
*/
