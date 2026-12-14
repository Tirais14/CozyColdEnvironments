#nullable enable
namespace CCEnvs.States
{
    public interface IStateTransition
    {
        IState? NextState { get; }

        IStateTransitionPredicate Condition { get; }
    }
}
