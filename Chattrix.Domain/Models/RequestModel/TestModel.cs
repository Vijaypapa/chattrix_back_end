namespace TLAB.Domain.Models.RequestModel
{
    public class TestModel
    {
        public int? Id { get; set; }
        public int Category_Id { get; set; }
        public string TestName { get; set; }
        public string? HSNCode { get; set; }
        public string? TestCode { get; set; }
        public int? TestRate { get; set; }
        public int? TestRatePrivate { get; set; }
        public int? TestRateGovernment { get; set; }
        public int? RequiredDay { get; set; }
        public string? TestMethod { get; set; }
        public int OrgId { get; set; }
    }
}
