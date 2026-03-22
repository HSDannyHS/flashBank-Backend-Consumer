using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Domain.DTO
{
    public class TransactionDto
    {
        public decimal Amount { get; set; }
        public DateTime DateProcess { get; set; }
    }
}
