using UnityEngine;

#nullable enable
namespace CCEnvs.UnityX.Components.Specialized
{
    [DisallowMultipleComponent]
    public sealed class DestroyAfterAwake : CCBehaviour
    {
        protected override void Awake()
        {
            base.Awake();
            Destroy(gameObject);
        }
    }
}
