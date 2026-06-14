using Akka.Actor;
using Akka.Event;

namespace ActorSystem;

public class UserDeletionActor : ReceiveActor
{
    private readonly ILoggingAdapter _log = Context.GetLogger();
    private readonly int _actorId;

    public UserDeletionActor(int actorId)
    {
        _actorId = actorId;
        Receive<DeleteUsersMessage>(HandleDeleteUsers);
    }

    private void HandleDeleteUsers(DeleteUsersMessage msg)
    {
        _log.Info($"UserDeletionActor {_actorId} starting deletion work...");
        
        foreach (var userId in msg.UserIds)
        {
            _log.Info($"UserDeletionActor {_actorId} deleting user {userId}");
            Thread.Sleep(100);
        }
        
        _log.Info($"UserDeletionActor {_actorId} finished work. Idling...");
    }

    protected override void PreStart()
    {
        _log.Info($"UserDeletionActor {_actorId} started");
        base.PreStart();
    }

    public static Props Props(int actorId)
    {
        return Akka.Actor.Props.Create(() => new UserDeletionActor(actorId));
    }
}
