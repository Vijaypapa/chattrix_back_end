using Chattrix.Domain.Common.Helper;

namespace TLAB.Domain.Models.DTO
{
    public class UserDTOModel
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string? RoleDescription { get; set; } = string.Empty;
        public string? FullName { get; set; } = string.Empty;
        public DateTime? Dob { get; set; }
        public string? Email { get; set; } = string.Empty;
        public string? Gender { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public string? ContactNumber { get; set; } = string.Empty;
        public string? Password { get; set; } = string.Empty;
        public string? PasswordHash => PasswordHelper.HashPassword(Password);
        public string? PanNumber { get; set; } = string.Empty;
        public string? AccountNumber { get; set; } = string.Empty;
        public string? BankAccountName { get; set; } = string.Empty;
        public string? BankBranch { get; set; } = string.Empty;
        public string? IFSCBranch { get; set; } = string.Empty;
        public DateTime? CreatedOn { get; set; }
        public bool? Isdeleted { get; set; } = false;
        public string? CityName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
        public string? OrganizationName { get; set; } = string.Empty;
        public string? GuidId { get; set; } = string.Empty;
        public DateTime? UpdatedOn { get; set; }
        public string? IPAddress { get; set; } = string.Empty;
    }
}
