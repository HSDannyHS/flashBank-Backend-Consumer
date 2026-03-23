using FlashBank.Application.Interfaces;
using FlashBank.Domain.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.UseCases.Transaction
{
    internal class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;

        public TransactionService(ITransactionRepository repository)
        {
            _repository = repository;
        }
        public async Task UpdateBalance(string numberAccount, long amount)
        {
            await _repository.UpdateBalance(numberAccount, amount);
        }
    }
}
