using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project
{
    internal class HelpCommand : ICommand
    {
        public string name => throw new NotImplementedException();

        public void Execute(commandcenter center)
        {
           center .showhelp ();
           
        }
    }
}
