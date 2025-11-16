using E_Commerce.Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Repositories
{
    public class CasheRepository : ICasheRepository
    {
        private readonly IDatabase _database;
        public CasheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string CasheKey)
        {
            var casheValue = await _database.StringGetAsync(CasheKey);
            return casheValue.IsNullOrEmpty ? null : casheValue.ToString();
        }

        public async Task SetAsync(string CasheKey, string CasheValue, TimeSpan TimeToLive)
        {
            await _database.StringSetAsync(CasheKey, CasheValue, TimeToLive);
        }
    }
}
