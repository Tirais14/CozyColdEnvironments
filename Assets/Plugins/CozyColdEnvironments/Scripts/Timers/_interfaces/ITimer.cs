using System;

#nullable enable
namespace CCEnvs.Timers
{
    public interface ITimer<T>
        where T : struct, IEquatable<T>, IComparable<T>
    {
        event Action OnStart;
        event Action OnStop;
        event Action OnTick;

        T TickDueTime { get; set; }
        T MillisecondsElapsed { get; }
        T SecondsElapsed { get; }
        T MinutesElapsed { get; }
        T HoursElapsed { get; }
        T DaysElapsed { get; }

        long TickCount { get; }

        bool IsStarted { get; }

        void Start(long? tickCount = null);

        void Stop();

        void Reset();

        void Restart(long? tickCount = null);
    }
}
