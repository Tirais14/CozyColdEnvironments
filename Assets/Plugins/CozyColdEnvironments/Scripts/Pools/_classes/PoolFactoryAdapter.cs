using CCEnvs.Patterns.Factories;
using UnityEngine;

#nullable enable
namespace CCEnvs.Pools
{
    public class PoolFactoryAdapter<T> : IFactory<T>, IFactoryNonGeneric
        where T : class
    {
        private readonly IObjectPool<T> pool;

        public PoolFactoryAdapter(IObjectPool<T> pool)
        {
            CC.Guard.IsNotNull(pool, nameof(pool));

            this.pool = pool;
        }

        public T Create()
        {
            return pool.Get().Value;
        }

        object IFactoryNonGeneric.Create(params object[] args)
        {
            return Create();
        }
    }
}
