using FlashBank.Application.DTO;
using FlashBank.Application.Exeptions;
using FlashBank.Application.Interfaces;
using FlashBank.Domain.DTO;
using FlashBank.Domain.Entities;
using FlashBank.Domain.Interfaces.Repository;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace FlashBank.Application.UseCases.Account
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _repository;
        //private readonly IKafkaConsumer _kafkaConsumer;

        public AccountService(IAccountRepository repository
            //, IKafkaConsumer kafkaConsumer
            )
        {
            _repository = repository;
            //_kafkaConsumer = kafkaConsumer;
        }

        public async Task<ResultService> GetHistoryQuery(string accountId, int page, int pageSize, DateTime starDate, DateTime endDate)
        {
            var query = new HistoryQueryDTO(accountId, page, pageSize, starDate, endDate);

            var result = await _repository.GetHistoryQuery(query);
            return new Domain.DTO.ResultService { success = true, codError = CodeExceptions.COD200, messaje = "Ok.", data = result};
        }
        public async Task<long> GetBalanceXAccount(string accountId)
        {
            var result = await _repository.GetBalanceXAccount(accountId);
            return result;
        }

        public async Task UpdateTransactionStatus(string sagaId, string status)
        {
            await _repository.UpdateTransactionStatus(sagaId, status);
        }
    }
}