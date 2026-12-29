using CCEnvs.Timers;
using CCEnvs.UnityX.Components;
using System;

#nullable enable
#pragma warning disable UNT0006
namespace CCEnvs.UnityX.Timers
{
    [NotContainsInjectableComponents]
    public abstract class UnityTimer<T> : CCBehaviour, ITimer<T>
        where T : struct, IEquatable<T>, IComparable<T>
    {
        private ITimer<T> timer = null!;

        protected bool IsUpdateTiming { get; private set; }
        protected bool IsFixedUpdateTiming { get; private set; }
        protected bool IsLateUpdateTiming { get; private set; }

        private TimerTiming timing;

        public event Action OnStart {
            add
            {
                timer.OnStart += value;
            }

            remove
            {
                timer.OnStart -= value;
            }
        }

        public event Action OnStop {
            add
            {
                timer.OnStop += value;
            }

            remove
            {
                timer.OnStop -= value;
            }
        }

        public event Action OnTick {
            add
            {
                timer.OnTick += value;
            }

            remove
            {
                timer.OnTick -= value;
            }
        }

        public TimerTiming Timing {
            get => timing;
            set
            {
                timing = value;

                IsUpdateTiming = false;
                IsFixedUpdateTiming = false;
                IsLateUpdateTiming = false;

                switch (value)
                {
                    case TimerTiming.Update:
                        IsUpdateTiming = true;
                        break;
                    case TimerTiming.FixedUpdate:
                        IsFixedUpdateTiming = true;
                        break;
                    case TimerTiming.LateUpdate:
                        IsLateUpdateTiming = true;
                        break;
                    default:
                        throw CC.ThrowHelper.InvalidOperationException(value);
                }
            }
        }

        public Func<T>? UpdateSecondsDeltaTimeProvider { get; set; }
        public Func<T>? FixedUpdateSecondsDeltaTimeProvider { get; set; }
        public Func<T>? LateUpdateSecondsDeltaTimeProvider { get; set; }

        public T TickDueTime { get => timer.TickDueTime; set => timer.TickDueTime = value; }
        public T MillisecondsElapsed => timer.MillisecondsElapsed;
        public T SecondsElapsed => timer.SecondsElapsed;
        public T MinutesElapsed => timer.MinutesElapsed;
        public T HoursElapsed => timer.HoursElapsed;
        public T DaysElapsed => timer.DaysElapsed;

        public long TickCount => timer.TickCount;

        public bool IsStarted => timer.IsStarted;

        protected override void Awake()
        {
            base.Awake();
        }

        protected void SetTimer(ITimer<T> timer)
        {
            this.timer = timer;
        }

        public void Start(long? tickCount = null)
        {
            timer.Start(tickCount);
        }

        public void Stop()
        {
            timer.Stop();
        }

        public void Reset()
        {
            timer.Reset();
        }

        public void Restart(long? tickCount = null)
        {
            timer.Restart(tickCount);
        }
    }
}
