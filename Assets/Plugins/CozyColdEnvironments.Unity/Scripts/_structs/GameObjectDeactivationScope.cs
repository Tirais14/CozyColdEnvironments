using CCEnvs.Collections;
using CCEnvs.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Threading;
using UnityEngine;

#nullable enable
namespace CCEnvs.UnityX
{
    public struct GameObjectDeactivationScope : IDisposable, IEquatable<GameObjectDeactivationScope>
    {
        private struct Source : IEquatable<Source>
        {
            private int count;

            public GameObjectDeactivationScope Value { get; }
            public int Count {
                readonly get => count;
                set => count = Math.Max(value, 0);
            }

            public Source(GameObjectDeactivationScope value, int count) : this()
            {
                Value = value;
                Count = count;
            }

            public static bool operator ==(Source left, Source right)
            {
                return left.Equals(right);
            }

            public static bool operator !=(Source left, Source right)
            {
                return !(left == right);
            }

            public readonly override bool Equals(object? obj)
            {
                return obj is Source source && Equals(source);
            }

            public readonly bool Equals(Source other)
            {
                return count == other.count &&
                       Value.Equals(other.Value) &&
                       Count == other.Count;
            }

            public readonly override int GetHashCode()
            {
                return HashCode.Combine(count, Value, Count);
            }
        }

        private static readonly Dictionary<GameObject, Source> sourceScopes = new(1);

        private readonly bool wasActive;
        private readonly bool isNested;
        private readonly bool supportNested;

        private readonly GameObject gameObject;

        private InlinedList32<GameObject> linkedGameObjects;

        public bool IsInitialized { get; }
        public readonly bool WasActive => wasActive;

        public GameObjectDeactivationScope(GameObject gameObject, InlinedList32<GameObject> linkedGameObjects = default, bool supportNested = true)
            :
            this()
        {
            CC.Guard.IsNotNull(gameObject, nameof(gameObject));

            this.gameObject = gameObject;
            this.linkedGameObjects = linkedGameObjects;
            this.supportNested = supportNested;

            wasActive = gameObject.activeSelf;
            gameObject.SetActive(false);

            IsInitialized = true;

            if (!sourceScopes.TryAdd(gameObject, new Source(this, 1)))
            {
                var sourceScope = sourceScopes[gameObject];
                sourceScope.Count++;
                sourceScopes[gameObject] = sourceScope;
                isNested = true;

                if (CCDebug<GameObjectDeactivationScope>.IsEnabled)
                {
                    this.PrintLog(DebugMessageBuilder.CreatePooled()
                        .AddMessage("Nested scope creation")
                        .AddProperty("GameObject", gameObject)
                        .AddProperty("IsSupportNested", supportNested)
                        .ToStringAndDispose()
                        );
                }
            }
        }

        public static bool operator ==(GameObjectDeactivationScope left, GameObjectDeactivationScope right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(GameObjectDeactivationScope left, GameObjectDeactivationScope right)
        {
            return !(left == right);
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

        public readonly override bool Equals(object? obj)
        {
            return obj is GameObjectDeactivationScope scope && Equals(scope);
        }

        public readonly bool Equals(GameObjectDeactivationScope other)
        {
            return wasActive == other.wasActive &&
                   isNested == other.isNested &&
                   supportNested == other.supportNested &&
                   EqualityComparer<GameObject>.Default.Equals(gameObject, other.gameObject) &&
                   linkedGameObjects.Equals(other.linkedGameObjects);
        }

        public readonly override int GetHashCode()
        {
            return HashCode.Combine(wasActive, isNested, supportNested, gameObject, linkedGameObjects);
        }

        private int disposed;
        public void Dispose()
        {
            if (!IsInitialized
                || Interlocked.Exchange(ref disposed, 1) != 0)
                return;

            bool wasActive = this.wasActive;

            if (supportNested && isNested)
                wasActive = sourceScopes[gameObject].Value.wasActive;

            gameObject.SetActive(wasActive);

            for (int i = 0; i < linkedGameObjects.Count; i++)
                linkedGameObjects[i].SetActive(wasActive);

            if (sourceScopes.TryGetValue(gameObject, out var sourceScope))
            {
                if (sourceScope.Count <= 1)
                    sourceScopes.Remove(gameObject);
                else
                {
                    sourceScope.Count--;
                    sourceScopes[gameObject] = sourceScope;
                }
            }
        }
    }
}
