using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class ClaimDTO
    {
        public int ClaimId { get; set; }
        public string ClaimNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int ClaimType { get; set; }
        public decimal ClaimedAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public DateTime IncidentDate { get; set; }
        public DateTime ClaimDate { get; set; }
        public int Status { get; set; }
        public string RejectionReason { get; set; }
        public int CustomerId { get; set; }
        public int PolicyId { get; set; }
    }
}
