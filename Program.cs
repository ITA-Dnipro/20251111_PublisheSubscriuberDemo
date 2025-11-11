namespace _20251111_PublisheSubscriuberDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Publisher p = new Publisher(3);
            Subscriber s = new Subscriber(p);

            p.Run();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;

            //p.Subscribe(DoHandler1);
            p.NewIteration += DoHandler1;

            p.Run();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;

            // p.Subscribe(DoHandler2);
            p.NewIteration += DoHandler2;

            p.Run();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;

            //p.Unsubscribe(DoHandler1);
            p.NewIteration -= DoHandler1;

            p.Run();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;

            Console.WriteLine("Total iterations handled by Subscriber: {0}", s.TotaIterationCount);
        }

        public static void DoHandler1(object sender, NewIterationEvetArgs args)
        {
            Console.WriteLine("\tProgram.Handler1: New iteration {0} started", args.IterationNumber);
        }

        public static void DoHandler2(object sender, NewIterationEvetArgs args)
        {
            Console.WriteLine("\t\tProgram.Handler2: New iteration {0} started", args.IterationNumber);
        }
    }
}
