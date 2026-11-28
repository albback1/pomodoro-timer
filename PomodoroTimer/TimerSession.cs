namespace PomodoroTimer;

internal enum TimerPhase { Work, ShortBreak, LongBreak }

internal sealed class TimerSession(TimeProvider clock)
{
    private DateTimeOffset? deadline;
    private TimeSpan remaining;
    private TimeSpan duration;

    public TimerPhase Phase { get; private set; }
    public int CompletedWork { get; private set; }
    public bool HasStarted { get; private set; }
    public bool IsRunning => deadline.HasValue;
    public TimeSpan Remaining => deadline is { } end
        ? TimeSpan.FromTicks(Math.Clamp((end - clock.GetUtcNow()).Ticks, 0, remaining.Ticks))
        : remaining;
    public int WorkedMinutes => Phase == TimerPhase.Work && HasStarted
        ? (int)(duration - Remaining).TotalMinutes
        : 0;

    public void Reset(int minutes)
    {
        CompletedWork = 0;
        Prepare(TimerPhase.Work, minutes);
    }

    public void Start()
    {
        deadline = clock.GetUtcNow() + remaining;
        HasStarted = true;
    }

    public void Pause()
    {
        remaining = Remaining;
        deadline = null;
    }

    public void Complete(int workMinutes, int breakMinutes, int relaxMinutes, int cycleLength)
    {
        if (Phase == TimerPhase.Work)
        {
            CompletedWork++;
            if (CompletedWork >= cycleLength)
                Prepare(TimerPhase.LongBreak, relaxMinutes);
            else
                Prepare(TimerPhase.ShortBreak, breakMinutes);
        }
        else
        {
            BeginNextWork(workMinutes);
        }
    }

    public void BeginNextWork(int minutes)
    {
        if (Phase == TimerPhase.LongBreak)
            CompletedWork = 0;
        Prepare(TimerPhase.Work, minutes);
    }

    private void Prepare(TimerPhase phase, int minutes)
    {
        deadline = null;
        Phase = phase;
        duration = remaining = TimeSpan.FromMinutes(minutes);
        HasStarted = false;
    }
}
