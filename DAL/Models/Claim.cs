using DotNetOpenAuth.InfoCard;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAL.Models.Enums.Enum;

namespace DAL.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        [Required]
        [StringLength(50)]
        public string ClaimNumber { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(1000)]
        public string Description { get; set; }

        public Enums.Enum.ClaimType ClaimType { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal ClaimedAmount { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? ApprovedAmount { get; set; }

        public DateTime IncidentDate { get; set; }
        public DateTime ClaimDate { get; set; } = DateTime.UtcNow;
        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;

        [StringLength(500)]
        public string RejectionReason { get; set; }

        
        public int CustomerId { get; set; }
        public int PolicyId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }

     
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }
        [ForeignKey("PolicyId")]
        public virtual Policy Policy { get; set; }
        public virtual ICollection<ClaimApproval> ClaimApprovals { get; set; } = new List<ClaimApproval>();
        public virtual ICollection<ClaimDocument> ClaimDocuments { get; set; } = new List<ClaimDocument>();
    }
}
