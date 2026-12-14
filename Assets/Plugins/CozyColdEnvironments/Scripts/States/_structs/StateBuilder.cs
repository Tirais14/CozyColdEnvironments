using CommunityToolkit.Diagnostics;
using System;
using UnityEngine;

#nullable enable
namespace CCEnvs.States
{
    public struct StateBuilder
    {
        public struct Actions
        {
            private readonly string id;

            private Action? onEnter;
            private Action? onUpdate;
            private Action? onFixedUpdate;
            private Action? onLateUpdate;
            private Action? onExit;

            public Actions(string id)
                :
                this()
            {
                Guard.IsNotNull(id, nameof(id));

                this.id = id;
            }

            public Actions OnEnter(Action? onEnter)
            {
                if (onEnter is not null)
                    this.onEnter += onEnter;

                return this;
            }

            public Actions OnUpdate(Action? onUpdate)
            {
                if (onUpdate is not null)
                    this.onUpdate += onUpdate;

                return this;
            }

            public Actions OnFixedUpdate(Action? onFixedUpdate)
            {
                if (onFixedUpdate is not null)
                    this.onFixedUpdate += onFixedUpdate;

                return this;
            }

            public Actions OnLateUpdate(Action? onLateUpdate)
            {
                if (onLateUpdate is not null)
                    this.onLateUpdate += onLateUpdate;

                return this;
            }

            public Actions OnExit(Action? onExit)
            {
                if (onExit is not null)
                    this.onExit += onExit;

                return this;
            }

            public readonly IState Build()
            {
                return new AnonymousState(id, onEnter, onUpdate, onFixedUpdate, onLateUpdate, onExit);
            }
        }

        public struct Actions<TState>
        {
            private readonly string id;

            private readonly TState state;

            private Action<TState>? onEnter;
            private Action<TState>? onUpdate;
            private Action<TState>? onFixedUpdate;
            private Action<TState>? onLateUpdate;
            private Action<TState>? onExit;

            public Actions(string id, TState state)
                :
                this()
            {
                Guard.IsNotNull(id, nameof(id));

                this.id = id;
                this.state = state;
            }

            public Actions<TState> OnEnter(Action<TState>? onEnter)
            {
                if (onEnter is not null)
                    this.onEnter += onEnter;

                return this;
            }

            public Actions<TState> OnUpdate(Action<TState>? onUpdate)
            {
                if (onUpdate is not null)
                    this.onUpdate += onUpdate;

                return this;
            }

            public Actions<TState> OnFixedUpdate(Action<TState>? onFixedUpdate)
            {
                if (onFixedUpdate is not null)
                    this.onFixedUpdate += onFixedUpdate;

                return this;
            }

            public Actions<TState> OnLateUpdate(Action<TState>? onLateUpdate)
            {
                if (onLateUpdate is not null)
                    this.onLateUpdate += onLateUpdate;

                return this;
            }

            public Actions<TState> OnExit(Action<TState>? onExit)
            {
                if (onExit is not null)
                    this.onExit += onExit;

                return this;
            }

            public readonly IState Build()
            {
                return new AnonymousState<TState>(id, state, onEnter, onUpdate, onFixedUpdate, onLateUpdate, onExit);
            }
        }

        public readonly struct Core
        {
            private readonly string id;

            public Core(string id)
            {
                Guard.IsNotNull(id, nameof(id));

                this.id = id;
            }

            public readonly Actions WithoutState()
            {
                return new Actions(id);
            }

            public readonly Actions<TState> WithState<TState>(TState state)
            {
                return new Actions<TState>(id, state);
            }
        }

        public readonly Core WithID(string id)
        {
            return new Core(id);
        }
    }
}
