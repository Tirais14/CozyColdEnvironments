using CCEnvs.Collections;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

#nullable enable
namespace CCEnvs.UnityX
{
    public struct GameObjectDeactivationScope : IDisposable
    {
        private readonly bool wasActive;

        private readonly GameObject gameObject;

        private InlinedList32<GameObject> linkedGameObjects;

        public bool IsInitialized { get; }
        public readonly bool WasActive => wasActive;

        public GameObjectDeactivationScope(GameObject gameObject, InlinedList32<GameObject> linkedGameObjects = default)
            :
            this()
        {
            CC.Guard.IsNotNull(gameObject, nameof(gameObject));

            this.gameObject = gameObject;
            wasActive = gameObject.activeSelf;
            this.linkedGameObjects = linkedGameObjects;
            gameObject.SetActive(false);

            IsInitialized = true;
        }

        public void LinkGameObjects(InlinedList32<GameObject> gameObjects)
        {
            if (gameObjects.Count == 0)
                return;

            var count = gameObjects.Count;
            for (int i = 0; i < count; i++)
                linkedGameObjects = linkedGameObjects.Add(gameObjects[i]);
        }

        public void LinkGameObjects(IEnumerable<GameObject> gameObjects)
        {
            CC.Guard.IsNotNull(gameObjects, nameof(gameObjects));

            foreach (var gameObject in gameObjects)
                linkedGameObjects = linkedGameObjects.Add(gameObject);
        }

        private int disposed;
        public void Dispose()
        {
            if (!IsInitialized
                || Interlocked.Exchange(ref disposed, 1) != 0)
                return;

            gameObject.SetActive(wasActive);

            for (int i = 0; i < linkedGameObjects.Count; i++)
                linkedGameObjects[i].SetActive(wasActive);
        }
    }
}
