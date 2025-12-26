
using Chattrix.Domain.Common.Helper;
using System.ComponentModel.DataAnnotations;

namespace TLAB.Domain.Models.RequestModel
{
    public class RegistrationModel
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string OrgName { get; set; }
        public int userRoleId { get; set; } = 0;

        public string PasswordHash
        {
            get => PasswordHelper.HashPassword(Password);
        }

        public RegistrationModel() { }
    }
}
