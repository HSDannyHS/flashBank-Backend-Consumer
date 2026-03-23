using FlashBank.Domain.DTO;
using FlashBank.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.Interfaces
{
    public interface IAccountService
    {
        Task<ResultService> GetHistoryQuery(string accountId, int page, int pageSize, DateTime starDate, DateTime endDate);

        Task<long> GetBalanceXAccount(string accountId);

        Task UpdateTransactionStatus(string sagaId, string status);
        
    }
}
