using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models.Enums
{
    public class Enum
    {
        public enum PolicyType
        {
            Life = 1,
            Health = 2,
            Auto = 3,
            Home = 4,
            Travel = 5
        }

        public enum PolicyStatus
        {
            Active = 1,
            Inactive = 2,
            Expired = 3,
            Cancelled = 4
        }

        public enum ClaimType
        {
            Medical = 1,
            Accident = 2,
            Property = 3,
            Life = 4,
            Disability = 5
        }

        public enum ClaimStatus
        {
            Submitted = 1,
            UnderReview = 2,
            Approved = 3,
            Rejected = 4,
            Paid = 5,
            Closed = 6
        }

        public enum ApprovalStatus
        {
            Pending = 1,
            Approved = 2,
            Rejected = 3
        }
    }
}
