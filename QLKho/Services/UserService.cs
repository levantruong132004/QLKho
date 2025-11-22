using Couchbase;
using QLKho.Models;

namespace QLKho.Services
{
    public class UserService
    {
        public UserService()
        {
        }

        public async Task<User?> GetByAccountId(string accountId)
        {
            var cluster = await CouchbaseConfig.GetCluster();
            var statement = "SELECT u.* FROM `shopdb`.`_default`.`users` u WHERE u.accountId = $accountId";
            var result = await cluster.QueryAsync<User>(statement, options =>
                options.Parameter("accountId", accountId));

            return await result.Rows.FirstOrDefaultAsync();
        }

        public async Task<User?> GetByUserId(string userId)
        {
            var cluster = await CouchbaseConfig.GetCluster();
            var statement = "SELECT u.* FROM `shopdb`.`_default`.`users` u WHERE u.userId = $userId";
            var result = await cluster.QueryAsync<User>(statement, options =>
                options.Parameter("userId", userId));

            return await result.Rows.FirstOrDefaultAsync();
        }
    }
}
