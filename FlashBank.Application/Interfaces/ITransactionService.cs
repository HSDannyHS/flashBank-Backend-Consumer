using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.Interfaces
{
    public interface ITransactionService
    {
        Task UpdateBalance(string numberAccount, long amount);
    }
}
