using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.DTO
{
    public sealed record TransactionRecordDTO(
    Guid SagaId,
    //Guid TransactionId,
    decimal Amount,
    string Currency,
    string Description,
    DateTime CreatedAtUtc);


}
