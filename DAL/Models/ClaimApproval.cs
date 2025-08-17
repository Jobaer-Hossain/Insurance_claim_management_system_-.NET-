using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAL.Models.Enums.Enum;

namespace DAL.Models
{
    public class ClaimApproval
    {
        [Key]
        public int ApprovalId { get; set; }

        public int ClaimId { get; set; }

        [Required]
        [StringLength(100)]
        public string ApproverName { get; set; }

        [Required]
        [StringLength(50)]
        public string ApproverRole { get; set; }

        public ApprovalStatus Status { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? ApprovedAmount { get; set; }

        [StringLength(500)]
        public string Comments { get; set; }

        public DateTime ApprovalDate { get; set; } = DateTime.UtcNow;

        
        [ForeignKey("ClaimId")]
        public virtual Claim Claim { get; set; }
    }
}
