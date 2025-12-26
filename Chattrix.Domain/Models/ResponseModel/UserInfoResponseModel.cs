using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TLAB.Domain.Models.ResponseModel
{
    public class UserInfoResponseModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? MobileNumber { get; set; }
        public string? IPAddress { get; set; }
        public int UserRoleId { get; set; }
        public string UserRoleName { get; set; }
        public int? OrganizationId { get; set; }
        public string? OrganizationName { get; set; }
    }
}
