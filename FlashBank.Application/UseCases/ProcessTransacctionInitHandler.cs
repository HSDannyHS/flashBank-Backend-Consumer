using FlashBank.Application.DTO;
using FlashBank.Application.Interfaces;
using FlashBank.Application.UseCases.Account;
using FlashBank.Domain.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.UseCases
{
    public class ProcessTransacctionInitHandler : IKafkaConsumer
    {
        private readonly IAccountService _accountService;
        private readonly ITransactionService _transactionService;

        public ProcessTransacctionInitHandler(IAccountService accountService, ITransactionService transactionService)
        {
            _accountService = accountService;
            _transactionService = transactionService;
        }

        public async Task ProcessConsumerInitAsync(TransactionRecordDTO evento, CancellationToken cancellationToken)
        {
            var balance = await _accountService.GetBalanceXAccount(evento.Account);

            if (balance < evento.Amount)
            {
                await _accountService.UpdateTransactionStatus(evento.SagaId,"REJECTED");

                return;
            }

            await _accountService.UpdateTransactionStatus(evento.SagaId, "APPROVED");
            long baanceResult = balance += evento.Amount;
            await _transactionService.UpdateBalance(evento.Account, baanceResult);
        }
    }
}