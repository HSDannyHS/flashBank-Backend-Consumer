using FlashBank.Domain.DTO;
using FlashBank.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Domain.Interfaces.Repository
{
    public interface IAccountRepository
    {
        Task<List<TransactionDto>> GetHistoryQuery(HistoryQueryDTO query);
        Task<long> GetBalanceXAccount(string account);

        Task UpdateTransactionStatus(string sagaId, string status);
    }
}
