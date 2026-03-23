using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Domain.Interfaces.Repository
{
    public interface ITransactionRepository
    {
        Task UpdateBalance(string numberAccount, long amount);
    }
}
