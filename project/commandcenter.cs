using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project
{
    public interface ICommand
    {
    string name { get; }
        void Execute(commandcenter center);
    }

    public class commandcenter
    {
        private readonly Dictionary<string, ICommand> _commands;

        public string username  { get ; private set ; }
       public  bool isoperational {  get; private set ; }
      public  int commandsprocessed {  get; private set ; }
        public commandcenter()
        {
            _commands = new Dictionary<string, ICommand>()
            {
                {"help", new HelpCommand() },
                {"status", new StatusCommand() },
                {"set_name", new SetNameCommand()},
            };    
            username = "guest";
            isoperational = true; 
            commandsprocessed = 0;

        }
        public  void showhelp()
        {
            Console.WriteLine("help - show all the commands and what they do");
            Console.WriteLine("set_name - for a new users ");
            Console.WriteLine("status - display the current username");
            Console.WriteLine("exit- error message");
        }

        public  string setusername()
        {
            string tmperoary = "";
            Console.WriteLine("enter the new name");
            tmperoary = Console.ReadLine();
            return tmperoary;
        }
        public  void showstatus(string username, bool isoperational, int commandsprocessed)
        {
            Console.WriteLine(username);
            Console.WriteLine(isoperational);
            Console.WriteLine(commandsprocessed);

       
       }
        public void run()
        {
            Console.WriteLine("welcome");
            string inpout = Console.ReadLine();


            while (inpout != "exit")
            {
              foreach (var command in _commands)
                {
                    if (inpout == command.Key)
                    {
                        command.Value.Execute(this);
                    }
                        
                }
                
                inpout = Console.ReadLine();
            }

            Console.WriteLine("Loop finished.");

        }
    }
}
