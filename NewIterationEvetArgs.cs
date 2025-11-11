using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20251111_PublisheSubscriuberDemo
{
    public class NewIterationEvetArgs: EventArgs
    {
        public int IterationNumber { get; private set; }

        public NewIterationEvetArgs(int iterationNumber)
        {
            IterationNumber = iterationNumber;
        }
    }
}
