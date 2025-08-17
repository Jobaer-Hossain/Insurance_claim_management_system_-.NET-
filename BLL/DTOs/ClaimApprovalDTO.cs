using System;

public class ClaimApprovalDTO
{
    public int ApprovalId { get; set; }
    public int ClaimId { get; set; }
    public int ApproverId { get; set; }              
    public string ApproverName { get; set; }
    public string ApproverRole { get; set; }
    public int Status { get; set; }
    public decimal? ApprovedAmount { get; set; }
    public string Comments { get; set; }
    public DateTime ApprovalDate { get; set; }
}
