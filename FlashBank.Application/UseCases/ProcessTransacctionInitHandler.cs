using FlashBank.Application.DTO;
using FlashBank.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.UseCases
{
    public class ProcessTransacctionInitHandler : IKafkaConsumer
    {
        //private readonly IAlmacenSagaTransacciones _almacenSaga;

        public ProcessTransacctionInitHandler()
        {
        }

        public Task ProcessConsumerInitAsync(TransactionRecordDTO evento, CancellationToken cancellationToken)
        {
            //var transaccion = Transaccion.Restaurar(
            //    evento.TransactionId,
            //    evento.SagaId,
            //    evento.Amount,
            //    evento.Currency,
            //    evento.Description,
            //    EstadoTransaccion.Pending,
            //    DateTime.SpecifyKind(evento.CreatedAtUtc, DateTimeKind.Utc),
            //    null);
            
            Console.Write("Termino... :::: " + evento);

            return Task.CompletedTask;
        }
    }
}