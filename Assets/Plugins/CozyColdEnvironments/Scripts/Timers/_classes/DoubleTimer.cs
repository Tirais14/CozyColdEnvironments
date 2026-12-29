#nullable enable
namespace CCEnvs.Timers
{
    public class DoubleTimer : Timer<double>
    {
        public override double MillisecondsElapsed => SecondsElapsed * 100;
        public override double MinutesElapsed => SecondsElapsed / 60;
        public override double HoursElapsed => SecondsElapsed / 3600;
        public override double DaysElapsed => SecondsElapsed / 216000;

        protected override double AddTwoTime(double left, double right)
        {
            return left + right;
        }
    }
}
