using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Domain.Entities
{
    [Table("TRANSACTION", Schema = "public")]
    public class Transactions
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }


        [Column("SAGAID")]
        public string SagaId { get; set; }

        [Column("ACCOUNTNUMBER")]
        public string AccountId { get; set; }

        [Column("MONEY")]
        public string Money { get; set; }

        [Column("AMOUNT")]
        public long Amount { get; set; }

        [Column("STATUS")]
        public string Status { get; set; }

        [Column("DESCRIPTION")]
        public string Description { get; set; }

        [Column("DATEPROCESS")]
        public DateTime DateProcess { get; set; }

    }
}
