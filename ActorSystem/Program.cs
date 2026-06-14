using Akka.Actor;

namespace ActorSystem;

class Program
{
    static void Main(string[] args)
    {
        var system = Akka.Actor.ActorSystem.Create("UserDeletionSystem");
        var rootActor = system.ActorOf(RootActor.Props(), "root-actor");
        
        Console.WriteLine("Actor system running. Press any key to exit...");
        Console.ReadKey();
        
        system.Terminate().Wait();
    }
}
