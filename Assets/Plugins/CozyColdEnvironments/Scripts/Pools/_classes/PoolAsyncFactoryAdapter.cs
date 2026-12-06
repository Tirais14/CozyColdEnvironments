using CCEnvs.Patterns.Factories;
using System.Threading.Tasks;

#nullable enable
namespace CCEnvs.Pools
{
    public class PoolAsyncFactoryAdapter<T> : IFactory<ValueTask<T>>, IFactoryNonGeneric
        where T : class
    {

        private readonly IObjectPoolAsync<T> pool;

        public PoolAsyncFactoryAdapter(IObjectPoolAsync<T> pool)
        {
            CC.Guard.IsNotNull(pool, nameof(pool));

            this.pool = pool;
        }

        public async ValueTask<T> Create()
        {
            return (await pool.GetAsync()).Value;
        }

        object IFactoryNonGeneric.Create(params object[] args)
        {
            return Create();
        }
    }
}
