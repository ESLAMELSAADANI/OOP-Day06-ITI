using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture
{
    internal class C:A
    {
        public override int Add()
        {
            Console.WriteLine("Add C Called");
            return 500;
        }
    }
}
