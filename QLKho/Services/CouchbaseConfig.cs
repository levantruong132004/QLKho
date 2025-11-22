using Couchbase;
using Couchbase.KeyValue;

namespace QLKho.Services
{
    public class CouchbaseConfig
    {
        private static ICluster _cluster;
        private static IBucket _bucket;
        private static ICouchbaseCollection _collection;

        public static async Task<ICouchbaseCollection> GetCollection()
        {
            if (_cluster == null)
            {
                _cluster = await Cluster.ConnectAsync(
                    "couchbase://localhost",
                    "Administrator",
                    "123456"
                );
            }

            if (_bucket == null)
                _bucket = await _cluster.BucketAsync("shopdb");

            if (_collection == null)
                _collection = _bucket.DefaultCollection();

            return _collection;
        }

        public static async Task<ICluster> GetCluster()
        {
            if (_cluster == null)
            {
                _cluster = await Cluster.ConnectAsync(
                    "couchbase://localhost",
                    "Administrator",
                    "123456"
                );
            }
            return _cluster;
        }
    }
}
