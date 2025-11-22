using Couchbase;
using Couchbase.Query;
using Couchbase.KeyValue;
using QLKho.Models;
using QLKho.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QLKho.Services
{
    public class AccountService
    {
        private readonly ICluster _cluster;
        private readonly ICouchbaseCollection _accountCollection;
        private readonly ICouchbaseCollection _userCollection;

        public AccountService()
        {
            _cluster = CouchbaseConfig.GetCluster().Result;
            var bucket = _cluster.BucketAsync("shopdb").Result;
            _accountCollection = bucket.Scope("_default").Collection("accounts");
            _userCollection = bucket.Scope("_default").Collection("users");
        }

        public async Task<Account?> Login(string username, string password)
        {
            var statement = "SELECT a.* FROM `shopdb`.`_default`.`accounts` a WHERE a.username = $username AND a.isActive = TRUE";
            var result = await _cluster.QueryAsync<Account>(statement, options =>
                options.Parameter("username", username));

            var account = await result.Rows.FirstOrDefaultAsync();

            if (account != null && PasswordHelper.VerifyPassword(password, account.password))
            {
                return account;
            }

            return null;
        }

        public async Task<List<Account>> GetAll()
        {
            var statement = "SELECT a.* FROM `shopdb`.`_default`.`accounts` a ORDER BY a.accountId";
            var result = await _cluster.QueryAsync<Account>(statement);
            return await result.Rows.ToListAsync();
        }

        public async Task<Account?> GetById(string id)
        {
            try
            {
                var result = await _accountCollection.GetAsync(id);
                return result.ContentAs<Account>();
            }
            catch (Couchbase.Core.Exceptions.KeyValue.DocumentNotFoundException)
            {
                return null;
            }
        }

        public async Task<string> Create(Account account, User user)
        {
            // Generate IDs
            account.id = IdGenerator.GenerateAccountId();
            account.accountId = account.id;
            
            user.id = IdGenerator.GenerateUserId();
            user.userId = user.id;
            user.accountId = account.accountId;
            user.role = account.role;

            // Hash password
            account.password = PasswordHelper.HashPassword(account.password);
            account.isActive = true;

            // Save account and user
            await _accountCollection.InsertAsync(account.id, account);
            await _userCollection.InsertAsync(user.id, user);

            return account.accountId;
        }

        public async Task Update(Account account)
        {
            await _accountCollection.UpsertAsync(account.id, account);
        }

        public async Task DeactivateAccount(string accountId)
        {
            var account = await GetById(accountId);
            if (account != null)
            {
                account.isActive = false;
                await _accountCollection.UpsertAsync(account.id, account);
            }
        }

        public async Task ActivateAccount(string accountId)
        {
            var account = await GetById(accountId);
            if (account != null)
            {
                account.isActive = true;
                await _accountCollection.UpsertAsync(account.id, account);
            }
        }

        public async Task<Account?> GetByUserId(string userId)
        {
            var statement = "SELECT a.* FROM `shopdb`.`_default`.`accounts` a WHERE a.accountId = (SELECT u.accountId FROM `shopdb`.`_default`.`users` u WHERE u.userId = $userId)";
            var result = await _cluster.QueryAsync<Account>(statement, options =>
                options.Parameter("userId", userId));

            return await result.Rows.FirstOrDefaultAsync();
        }
    }
}
