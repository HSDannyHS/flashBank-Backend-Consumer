using Dapper;
using FlashBank.Application.DTO;
using FlashBank.Application.Interfaces;
using FlashBank.Domain.DTO;
using FlashBank.Domain.Entities;
using FlashBank.Domain.Interfaces.Repository;
using FlashBank.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;

namespace FlashBank.Infrastructure.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly IContextDatabase _context;
        private readonly ICacheService _cache;

        public AccountRepository(IContextDatabase context, ICacheService cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<long> GetBalanceXAccount(string account)
        {
            var balance = await _context.Account
            .AsNoTracking()
            .Where(x => x.AccountNumber == account)
            .Select(x => x.Balance)
            .FirstOrDefaultAsync();

            return balance;
        }
        public async Task UpdateTransactionStatus(string sagaId, string status)
        {
            try
            {
                var existing = await _context.Transactions
                    .FirstOrDefaultAsync(x => x.SagaId == sagaId);

                if (existing == null)
                {
                    throw new Exception($"Transacción no encontrada para SagaId: {sagaId}");
                }

                existing.Status = status;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // loggear error
                throw;
            }
        }
        public async Task<List<TransactionDto>> GetHistoryQuery(HistoryQueryDTO query)
        {
            var today = DateTime.Today;
            var firstDayCurrentMonth = new DateTime(today.Year, today.Month, 1);

            bool useCache = query.EndDate < firstDayCurrentMonth;

            string cacheKey = string.Empty;
            if (useCache)
            {
                cacheKey = $"account:{query.AccountId}:{query.StarDate:yyyy-MM}";
            }

            if (useCache)
            {
                var cached = await _cache.GetAsync<List<TransactionDto>>(cacheKey);
                if (cached != null)
                {
                    return cached
                        .Skip((query.Page - 1) * query.PageSize)
                        .Take(query.PageSize)
                        .ToList();
                }
            }
            var startDateUtc = DateTime.SpecifyKind(query.StarDate, DateTimeKind.Utc);
            var endDateUtc = DateTime.SpecifyKind(query.EndDate, DateTimeKind.Utc);
            
            var dataQuery = _context.Transactions
                .Where(x => x.AccountId == query.AccountId)
                .Where(x => x.DateProcess.Date >= startDateUtc.Date)
                .Where(x => x.DateProcess.Date <= endDateUtc.Date);

            var data = await dataQuery
                .OrderByDescending(x => x.DateProcess)
                .Select(x => new TransactionDto
                {
                    Amount = x.Amount,
                    DateProcess = x.DateProcess
                })
                .ToListAsync();

            if (useCache)
            {
                await _cache.SetAsync(cacheKey, data, TimeSpan.FromDays(30));
            }

            return data
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();
        }



        public async Task<List<TransactionDto>> GetHistoryQuerySP(HistoryQueryDTO query)
        {
            var connection = _context.Database.GetDbConnection();

            var result = await connection.QueryAsync<TransactionDto>(
                "SELECT * FROM get_account_history(@AccountId, @Page, @PageSize)",
                new
                {
                    AccountId = query.AccountId,
                    Page = query.Page,
                    PageSize = query.PageSize
                });

            return result.ToList();

        }

        
    }
}