#nullable enable
namespace CCEnvs.Timers
{
    public class FloatTimer : Timer<float>
    {
        public override float MillisecondsElapsed => SecondsElapsed * 100f;
        public override float MinutesElapsed => SecondsElapsed / 60f;
        public override float HoursElapsed => SecondsElapsed / 3600f;
        public override float DaysElapsed => SecondsElapsed / 216000f;

        protected override float AddTwoTime(float left, float right)
        {
            return left + right;
        }
    }
}
