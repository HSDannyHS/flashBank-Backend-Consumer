using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Domain.Entities
{
    [Table("ACCOUNT", Schema = "public")]
    public class Account
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("ACCOUNTNUMBER")]
        public string AccountNumber { get; set; }

        [Column("BALANCE")]
        public long Balance { get; set; }

        [Column("CURRENCY")]
        public string Currency { get; set; }

        [Column("DATEPROCESS")]
        public DateTime DateProcess { get; set; }
    }
}