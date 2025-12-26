
using Chattrix.Domain.Entities;

namespace TLAB.Domain.Models.RequestModel
{
    public class UserAuthResponseModel
    {
        public string GuidId { get; set; } = null!;
        public int RoleId { get; set; }
        public string RoleName { get; set; } = null!;
        public string FullName { get; set; }
        public string Email { get; set; } = null!;

        public UserAuthResponseModel() { }
        public UserAuthResponseModel(User user)
        {
            this.FullName = user.Username;
            this.GuidId = user.GuidId;
            this.Email = user.Email;
            this.RoleId = user.RoleId;
            //this.RoleName = user.Role.RoleName;
        }
    }
}
