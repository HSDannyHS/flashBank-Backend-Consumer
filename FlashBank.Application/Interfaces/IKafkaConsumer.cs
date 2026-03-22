using FlashBank.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.Interfaces
{
    public interface IKafkaConsumer
    {
        Task ProcessConsumerInitAsync(TransactionRecordDTO evento, CancellationToken cancellationToken);
    }
}
