namespace ActorSystem;

public class DeleteUsersMessage
{
    public List<int> UserIds { get; }

    public DeleteUsersMessage(List<int> userIds)
    {
        UserIds = userIds;
    }
}

public class StartMassCheckMessage { }

public class TriggerDailyCheck { }
