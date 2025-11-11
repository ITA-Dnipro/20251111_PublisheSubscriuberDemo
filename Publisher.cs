using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20251111_PublisheSubscriuberDemo
{
    public class Publisher
    {
        private int _iterationsCount;
        private NewIterationDelegate _newIteration = null;

        public event NewIterationDelegate NewIteration
        {
            add    // Subscribe()
            {
                // validation can be added here
                _newIteration += value;
            }
            remove    // Unsubscribe()
            {
                // validation can be added here
                _newIteration -= value;
            }
        }

        //public void Subscribe(NewIterationDelegate handler)
        //{
        //    // validation can be added here
        //    _newIteration += handler;
        //}

        //public void Unsubscribe(NewIterationDelegate handler)
        //{
        //    // validation can be added here
        //    _newIteration -= handler;
        //}

        public Publisher(int iterationsCount)
        {
            _iterationsCount = iterationsCount;
        }

        public void Run()
        { 
            for (int i = 0; i < _iterationsCount; i++)
            {
                if (_newIteration != null)
                {
                    //_newIteration(i);
                    _newIteration(this, new NewIterationEvetArgs(i));
                }

                Console.WriteLine("Publisher.Run(), i = {0}", i);
            }
        }

    }
}
