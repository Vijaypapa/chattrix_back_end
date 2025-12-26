
using Chattrix.Domain.Entities;
using TLAB.Domain.Models.RequestModel;
using TLAB.Domain.Models.ResponseModel;

namespace TLAB.Domain.Abstractions
{
    public interface IAuthRepository
    {
        User GetUserByEmail(string email);
        User GetUserByGuidId(string guidId);
        void UpdateUserPassword(int userId, string tempPassword);
        UserAuthResponseModel Login(AuthRequestModel authRequest);
        ResponseModel<bool> Registration(RegistrationModel authRequestModel);
    }
}
