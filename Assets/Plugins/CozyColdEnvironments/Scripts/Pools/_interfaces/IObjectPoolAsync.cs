#nullable enable
using CCEnvs.Patterns.Factories;
using System.Threading;
using System.Threading.Tasks;

namespace CCEnvs.Pools
{
    public interface IObjectPoolAsync<T> : IObjectPoolBase<T>
        where T : class
    {
        ValueTask<PooledObject<T>> GetAsync(CancellationToken cancellationToken = default);
    }

    public static class IObjectPoolAsyncExtensions
    {
        public static IFactory<ValueTask<T>> AsFactory<T>(this IObjectPoolAsync<T> pool)
            where T : class
        {
            return new PoolAsyncFactoryAdapter<T>(pool);
        }
    }
}
