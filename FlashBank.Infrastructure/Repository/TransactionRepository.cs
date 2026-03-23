using FlashBank.Application.Interfaces;
using FlashBank.Domain.Interfaces.Repository;
using FlashBank.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Infrastructure.Repository
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly IContextDatabase _context;
        public TransactionRepository(IContextDatabase context)
        {
            _context = context;
        }

        public async Task UpdateBalance(string numberAccount, long amount)
        {

            try
            {
                var existing = await _context.Account
                    .FirstOrDefaultAsync(x => x.AccountNumber == numberAccount);

                // 🔹 Actualizar campos
                existing.Balance = amount;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // loggear error
                throw;
            }
        }
    }
}
