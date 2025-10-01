/* You are developing a program to manage a call queue of customers using the Queue  in C#. 
 * The program creates a queue of callers and demonstrates the functionality of enqueueing 
 * elements into the queue and iterating over the elements and dequeuing. */


public class Caller
{
    public string Name { get; set; }
    public string PhoneNumber { get; set; }

    public Caller(string name, string phoneNumber)
    {
        Name = name; 
        PhoneNumber = phoneNumber;
    }

    public override string ToString()
    {
        return $"{Name} ({PhoneNumber})";
    }
}

class Program
{
    static void Main()
    {
        Queue<Caller> callQueue = new Queue<Caller>();

        callQueue.Enqueue(new Caller("Jerry", "425-612-4567"));
        callQueue.Enqueue(new Caller("Jane", "425-392-8362"));
        callQueue.Enqueue(new Caller("Eliza", "206-717-9471"));

        Console.WriteLine("Current Queue of Callers:");

        foreach (var caller in callQueue)
        {
            Console.WriteLine(caller);
        }

        Console.WriteLine("Serving callers in order");

        while (callQueue.Count > 0)
        {
            Caller currentCaller = callQueue.Dequeue();

            foreach (var waitingCaller in callQueue)
            {
                Console.WriteLine($"{waitingCaller.Name}, please wait. You are still in the queue.");
            }

            Thread.Sleep(10000);

            Console.WriteLine($"Now Serving {currentCaller}");

            Thread.Sleep(10000);

        }

        Console.WriteLine("All callers have been served.");
    }
}