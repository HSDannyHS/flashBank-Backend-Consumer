using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.DTO
{
    public sealed record TransactionRecordDTO(
    string SagaId,
    //Guid TransactionId,
    string Account,
    long Amount,
    string Currency,
    string Description,
    DateTime CreatedAtUtc);


}
