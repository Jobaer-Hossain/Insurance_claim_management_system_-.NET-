using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class ClaimFilterDTO
    {
        public int? CustomerId { get; set; }
        public int? PolicyId { get; set; }
        public int? ClaimStatus { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
