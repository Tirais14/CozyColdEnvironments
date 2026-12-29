using CCEnvs.Timers;
using UnityEngine;

#nullable enable
namespace CCEnvs.UnityX.Timers
{
    public sealed class FloatUnityTimer : UnityTimer<float>
    {
        private static Transform? sceneParent;

        private readonly FloatTimer timer = new();

        public static FloatUnityTimer Create(bool isStatic = false)
        {
            var go = new GameObject("FloatTimer", typeof(FloatUnityTimer));

            if (isStatic)
                go.transform.SetParent(UnityTimerParent.Self.transform);
            else
                go.transform.SetParent(GetOrCreateSceneParent());

            return go.Q<FloatUnityTimer>();
        }

        private static Transform GetOrCreateSceneParent()
        {
            if (sceneParent == null)
                sceneParent = new GameObject("___FloatTimers").transform;

            return sceneParent;
        }

        private void Update()
        {
            timer.Tick(UpdateSecondsDeltaTimeProvider?.Invoke() ?? Time.deltaTime);
        }

        private void FixedUpdate()
        {
            timer.Tick(FixedUpdateSecondsDeltaTimeProvider?.Invoke() ?? Time.fixedDeltaTime);
        }

        private void LateUpdate()
        {
            timer.Tick(LateUpdateSecondsDeltaTimeProvider?.Invoke() ?? Time.deltaTime);
        }
    }
}
