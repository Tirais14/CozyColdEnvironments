#nullable enable
using CCEnvs.Patterns.Factories;

namespace CCEnvs.Pools
{
    public interface IObjectPool<T> : IObjectPoolBase<T>
        where T : class
    {
        PooledObject<T> Get();
    }

    public static class IObjectPoolExtensions
    {
        public static IFactory<T> AsFactory<T>(this IObjectPool<T> pool)
            where T : class
        {
            return new PoolFactoryAdapter<T>(pool);
        }
    }
}
