using System;

#nullable enable
namespace CCEnvs.Timers
{
    public class AnonymousTimer<T> : Timer<T>
        where T : struct, IEquatable<T>
    {
        private readonly Func<T, T, T> addTwoTimerAction;
        private readonly Func<T, T> secondsToMillisecondsConverter;
        private readonly Func<T, T> secondsToMinutesConverter;
        private readonly Func<T, T> secondsToHoursConverter;
        private readonly Func<T, T> secondsToDaysConverter;

        public override T MillisecondsElapsed => secondsToMillisecondsConverter(SecondsElapsed);
        public override T MinutesElapsed => secondsToMinutesConverter(SecondsElapsed);
        public override T HoursElapsed => secondsToHoursConverter(MinutesElapsed);
        public override T DaysElapsed => secondsToDaysConverter(HoursElapsed);

        public AnonymousTimer(
            Func<T, T, T> addTwoTimerAction,
            Func<T, T> secondsToMillisecondsConverter,
            Func<T, T> secondsToMinutesConverter,
            Func<T, T> secondsToHoursConverter,
            Func<T, T> secondsToDaysConverter
            )
        {
            CC.Guard.IsNotNull(addTwoTimerAction, nameof(addTwoTimerAction), true, false);
            CC.Guard.IsNotNull(secondsToMillisecondsConverter, nameof(secondsToMillisecondsConverter), true, false);
            CC.Guard.IsNotNull(secondsToMinutesConverter, nameof(secondsToMinutesConverter), true, false);
            CC.Guard.IsNotNull(secondsToHoursConverter, nameof(secondsToHoursConverter), true, false);
            CC.Guard.IsNotNull(secondsToDaysConverter, nameof(secondsToDaysConverter), true, false);

            this.addTwoTimerAction = addTwoTimerAction;
            this.secondsToMillisecondsConverter = secondsToMillisecondsConverter;
            this.secondsToMinutesConverter = secondsToMinutesConverter;
            this.secondsToHoursConverter = secondsToHoursConverter;
            this.secondsToDaysConverter = secondsToDaysConverter;
        }

        protected override T AddTwoTime(T left, T right) => addTwoTimerAction(left, right);
    }
}
