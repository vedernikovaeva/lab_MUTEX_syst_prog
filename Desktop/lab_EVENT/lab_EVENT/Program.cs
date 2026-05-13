using System;
using System.Linq;
using System.Threading;

class Program
{
    static AutoResetEvent event1 = new AutoResetEvent(false); 
    static AutoResetEvent event2 = new AutoResetEvent(false); 

    static bool stopProgram = false;
    static int[] arrayX;
    static int[] arrayY;
    static Random rand = new Random();

    static void Main()
    {
        Console.WriteLine("Натисніть ESC для завершення роботи...");

        Thread producer = new Thread(ProducerStep); 
        Thread consumer = new Thread(ConsumerStep);

        producer.Start();
        consumer.Start();

        event2.Set();

        while (true)
        {
            if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape)
            {
                stopProgram = true;
                event1.Set();
                event2.Set();
                break;
            }
            Thread.Sleep(100);
        }

        producer.Join();
        consumer.Join();
        Console.WriteLine("Програму завершено.");
    }

    static void ProducerStep()
    {
        while (!stopProgram)
        {
            event2.WaitOne(); 
            if (stopProgram) break;

            int size = rand.Next(10, 21);
            arrayX = new int[size];
            arrayY = new int[size];

            for (int i = 0; i < size; i++)
            {
                arrayX[i] = rand.Next(-50, 51); 
                arrayY[i] = rand.Next(-50, 51);
            }

            Console.WriteLine($"\n[Потік 1] Створено масиви розміром {size}");
            Console.WriteLine($"X: {string.Join(", ", arrayX)}");
            Console.WriteLine($"Y: {string.Join(", ", arrayY)}");

            event1.Set(); 
        }
    }

    static void ConsumerStep()
    {
        while (!stopProgram)
        {
            event1.WaitOne(); 
            if (stopProgram) break;

            int maxValX = arrayX.Max();
            int lastIdxX = Array.LastIndexOf(arrayX, maxValX);

            int maxValY = arrayY.Max();
            int lastIdxY = Array.LastIndexOf(arrayY, maxValY);

            Console.WriteLine($"[Потік 2] Max X: {maxValX} (інд. {lastIdxX}), Max Y: {maxValY} (інд. {lastIdxY})");

            Thread.Sleep(1000); 
            event2.Set(); 
        }
    }
}