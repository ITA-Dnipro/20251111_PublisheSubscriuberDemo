using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20251111_PublisheSubscriuberDemo
{
    public class Subscriber
    {
        public int TotaIterationCount { get; private set; } = 0;

        public Subscriber(Publisher p)
        {
            p.NewIteration += Handler1;
        }

        private void Handler1(object sender, NewIterationEvetArgs args)
        {
            ++TotaIterationCount;
        }
    }
}
