using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Domain.DTO
{
    public class HistoryQueryDTO
    {
        public string AccountId { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public DateTime StarDate { get; set; }
        public DateTime EndDate {  get; set; }

        public HistoryQueryDTO(string accountId, int page, int pageSize, DateTime starDate, DateTime endDate)
        {
            AccountId = accountId;
            Page = page;
            PageSize = pageSize;
            StarDate = starDate;
            EndDate = endDate;
        }
    }
}
