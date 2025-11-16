using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface ICasheRepository
    {
        Task<string?> GetAsync(string CasheKey);
        Task SetAsync(string CasheKey, string CasheValue, TimeSpan TimeToLive);
    }
}
