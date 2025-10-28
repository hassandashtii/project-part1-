using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace project
{
    public class Program
    {
       public static void Main(string[] args)
        {
            string username = "guest";
            bool isoperational = true;
            int commandsprocessed = 0;

            Console.WriteLine("welcome");
            string inpout = Console.ReadLine();
             

            while (inpout != "exit")
            {
                switch (inpout)
                {
                    case "help":
                        showhelp();
                        break;

                    case "set_name":
                        username= setusername();
                        break;

                    case "status":
                        showstatus(username,isoperational,commandsprocessed);
                        break;

                    // ... more cases as needed
                    case "exit":
                        break;
                    default:
                        Console.WriteLine("enter valde inpout");
                        break;
                        
                }
                inpout = Console.ReadLine();
            }

            Console.WriteLine("Loop finished.");

            
        }

        public static void showhelp()
        {
            Console.WriteLine("help - show all the commands and what they do");
            Console.WriteLine("set_name - for a new users ");
            Console.WriteLine("status - display the current username");
            Console.WriteLine("exit- error message");
        }

        public static string  setusername()
        {
            string tmperoary = "";
            Console.WriteLine("enter the new name");
            tmperoary= Console.ReadLine();
            return tmperoary;
        }
        public static void showstatus(string username , bool isoperational , int commandsprocessed)
        {
            Console.WriteLine(username);
            Console.WriteLine(isoperational);
            Console.WriteLine(commandsprocessed);

        }
    }
}
