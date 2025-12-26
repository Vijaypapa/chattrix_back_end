namespace TLAB.Domain.Models.RequestModel
{
    public class AgencyModel
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Pincode { get; set; }
        public string? Email { get; set; }
        public string? GstNo { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedOn { get; set; }
        public int OrgId { get; set; }
    }
}
