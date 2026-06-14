using Akka.Actor;
using Akka.Event;

namespace ActorSystem;

public class RootActor : ReceiveActor
{
    private readonly ILoggingAdapter _log = Context.GetLogger();
    private readonly IActorRef _massCheckActor;
    private ICancelable? _scheduledTask;

    public RootActor()
    {
        _massCheckActor = Context.ActorOf(MassCheckActor.Props(), "mass-check-actor");
        Receive<TriggerDailyCheck>(_ => TriggerDailyCheckHandler());
        
        ScheduleDailyCheck();
    }

    private void ScheduleDailyCheck()
    {
        var now = DateTime.Now;
        var tomorrow = now.AddDays(1).Date;
        var timeToWait = tomorrow - now;
        
        _log.Info($"Scheduling next daily check for {tomorrow} (waiting {timeToWait.TotalHours:F2} hours)");
        
        _scheduledTask = Context.System.Scheduler.ScheduleTellOnceCancelable(
            timeToWait,
            Self,
            new TriggerDailyCheck(),
            Self);
    }

    private void TriggerDailyCheckHandler()
    {
        _log.Info("RootActor triggering daily mass check");
        _massCheckActor.Tell(new StartMassCheckMessage());
        ScheduleDailyCheck();
    }

    protected override void PreStart()
    {
        _log.Info("RootActor started, triggering initial check");
        _massCheckActor.Tell(new StartMassCheckMessage());
        base.PreStart();
    }

    protected override void PostStop()
    {
        _scheduledTask?.Cancel();
        base.PostStop();
    }

    public static Props Props()
    {
        return Akka.Actor.Props.Create(() => new RootActor());
    }
}
