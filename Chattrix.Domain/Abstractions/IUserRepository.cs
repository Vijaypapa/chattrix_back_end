
using Chattrix.Domain.Entities;
using TLAB.Domain.Models.RequestModel;
using TLAB.Domain.Models.ResponseModel;

namespace Chattrix.Domain.Abstractions
{
    public interface IUserRepository
    {
        User GetUserByEmail(string email);
        User GetUserByGuidId(string guidId);
        bool ResetUserPassword(string userId, string oldPassword, string newPassword);
        UserInfoResponseModel? GetUserInfoByGuidId(string guidId);
        bool UpdateUserInfo(string guidId, UpdateUserRequest model);
    }
}
