using System;

#nullable enable
namespace CCEnvs.Timers
{
    public static class Timer
    {
        public static ITimer<T> Create<T>(
            Func<T, T, T> addTwoTimeAction,
            Func<T, T> secondsToMillisecondsConverter,
            Func<T, T> secondsToMinutesConverter,
            Func<T, T> secondsToHoursConverter,
            Func<T, T> secondsToDaysConverter
            )
            where T : struct, IEquatable<T>, IComparable<T>
        {
            return new AnonymousTimer<T>(
                addTwoTimeAction,
                secondsToMillisecondsConverter,
                secondsToMinutesConverter,
                secondsToHoursConverter,
                secondsToDaysConverter
                );
        }
    }

    public abstract class Timer<T> : ITimer<T>
        where T : struct, IEquatable<T>, IComparable<T>
    {
        private long? tickCountLimiter;

        public event Action? OnStart;
        public event Action? OnStop;
        public event Action? OnTick;

        private T lastTickTime;

        public T TickDueTime { get; set; }
        public abstract T MillisecondsElapsed { get; }
        public T SecondsElapsed { get; private set; }
        public abstract T MinutesElapsed { get; }
        public abstract T HoursElapsed { get; }
        public abstract T DaysElapsed { get; }

        public bool IsStarted { get; private set; }

        public long TickCount { get; private set; }

        public void Tick(T secondsDelta)
        {
            if (!IsStarted)
                return;

            if (tickCountLimiter is not null && tickCountLimiter.Value >= TickCount)
                return;

            SecondsElapsed = AddTwoTime(SecondsElapsed, secondsDelta);
            lastTickTime = AddTwoTime(lastTickTime, secondsDelta);

            if (IsDueTimeElapsed())
            {
                OnTick?.Invoke();
                lastTickTime = default;
                TickCount++;
            }
        }

        public virtual void Reset()
        {
            SecondsElapsed = default;
        }

        public void Restart(long? tickCount = null)
        {
            Reset();
            Start(tickCount);
        }

        public void Start(long? tickCount = null)
        {
            tickCountLimiter = tickCount;
            IsStarted = true;
        }

        public void Stop()
        {
            IsStarted = false;
        }

        protected abstract T AddTwoTime(T left, T right);

        protected bool IsDueTimeElapsed()
        {
            return lastTickTime.CompareTo(TickDueTime) >= 0;
        }
    }
}
