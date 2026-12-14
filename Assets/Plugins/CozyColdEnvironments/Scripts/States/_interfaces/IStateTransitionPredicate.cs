#nullable enable
namespace CCEnvs.States
{
    public interface IStateTransitionPredicate
    {
        bool Evaluate();
    }
}
