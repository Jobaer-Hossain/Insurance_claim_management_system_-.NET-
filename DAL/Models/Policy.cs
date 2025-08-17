using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static DAL.Models.Enums.Enum;

namespace DAL.Models
{
    public class Policy
    {
        [Key]
        public int PolicyId { get; set; }

        [Required]
        [StringLength(50)]
        public string PolicyNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string PolicyName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public PolicyType PolicyType { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal PremiumAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal CoverageAmount { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public PolicyStatus Status { get; set; } = PolicyStatus.Active;

        public int CustomerId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }
        public virtual ICollection<Claim> Claims { get; set; } = new List<Claim>();
    }
}
