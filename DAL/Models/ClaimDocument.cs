using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class ClaimDocument
    {
        [Key]
        public int DocumentId { get; set; }

        public int ClaimId { get; set; }

        [Required]
        [StringLength(200)]
        public string FileName { get; set; }

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; }

        [Required]
        [StringLength(50)]
        public string FileType { get; set; }

        public long FileSize { get; set; }

        public DateTime UploadedDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string UploadedBy { get; set; }

        
        [ForeignKey("ClaimId")]
        public virtual Claim Claim { get; set; }
    }
}
