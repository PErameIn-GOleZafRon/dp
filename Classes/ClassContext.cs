using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace intfc.Classes
{
    internal class ClassContext
    {
        public static ApplicationData.InterfaceEntities GetContext()
        {
            return new ApplicationData.InterfaceEntities();
        }
    }
}
