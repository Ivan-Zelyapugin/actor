using Akka.Actor;
using Akka.Event;

namespace ActorSystem;

public class MassCheckActor : ReceiveActor
{
    private readonly ILoggingAdapter _log = Context.GetLogger();
    private readonly List<IActorRef> _deletionActors = new();

    public MassCheckActor()
    {
        Receive<StartMassCheckMessage>(HandleStartMassCheck);
        
        for (int i = 0; i < 10; i++)
        {
            var actor = Context.ActorOf(UserDeletionActor.Props(i), $"deletion-actor-{i}");
            _deletionActors.Add(actor);
        }
    }

    private void HandleStartMassCheck(StartMassCheckMessage msg)
    {
        _log.Info("MassCheckActor starting mass check...");
        
        var allUserIds = Enumerable.Range(1, 100).ToList();
        var chunks = allUserIds.Chunk(10).ToList();
        
        for (int i = 0; i < _deletionActors.Count; i++)
        {
            if (i < chunks.Count)
            {
                _deletionActors[i].Tell(new DeleteUsersMessage(chunks[i].ToList()));
            }
        }
    }

    protected override void PreStart()
    {
        _log.Info("MassCheckActor started");
        base.PreStart();
    }

    public static Props Props()
    {
        return Akka.Actor.Props.Create(() => new MassCheckActor());
    }
}
