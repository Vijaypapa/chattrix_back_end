//using MED.Domain.Entities;

using Chattrix.Domain.Common.Helper;
using Chattrix.Domain.Entities;
using Chattrix.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using TLAB.Domain.Abstractions;
using TLAB.Domain.Models.RequestModel;
using TLAB.Domain.Models.ResponseModel;

namespace TLAB.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ChattrixDbContext _context;

        public AuthRepository(ChattrixDbContext context)
        {
            _context = context;
        }

        User IAuthRepository.GetUserByGuidId(string guidId) => _context.Users.FirstOrDefault(x => x.GuidId == guidId && x.IsActive == true);

        UserAuthResponseModel IAuthRepository.Login(AuthRequestModel authRequest)
        {
            var user = _context.Users.Include(x => x.Role)
                                           .FirstOrDefault(x => x.IsActive == true &&
                                                                     x.Email.Equals(authRequest.Email) &&
                                                                    (x.PasswordHash.Equals(authRequest.PasswordHash) ||
                                                                     x.PasswordHash.Equals(authRequest.Password)));
            if (user == null)
                return null;

            return new UserAuthResponseModel(user);
        }

        ResponseModel<bool> IAuthRepository.Registration(RegistrationModel authRequestModel)
        {
            // Validate input using string.IsNullOrWhiteSpace to catch empty or whitespace strings
            if (string.IsNullOrWhiteSpace(authRequestModel.Email) ||
                string.IsNullOrWhiteSpace(authRequestModel.Password) ||
                string.IsNullOrWhiteSpace(authRequestModel.OrgName))
            {
                return new ResponseModel<bool>(404, "Email, password, and organization name are required.");
            }

            // Check if email already exists
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == authRequestModel.Email && u.IsActive == true);
            if (existingUser != null)
            {
                return new ResponseModel<bool>(409, "Email is already registered. Please use a different email.");
            }

            // ✅ Check if organization name already exists (case-insensitive)

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                
                var user = new User
                {
                    Username = authRequestModel.FullName,
                    Email = authRequestModel.Email,
                    PasswordHash = authRequestModel.PasswordHash,
                    RoleId = authRequestModel.userRoleId,
                    GuidId = Guid.NewGuid().ToString(),
                    //CreatedOn = DateTime.UtcNow,
                    //UpdatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                transaction.Commit();

                return new ResponseModel<bool>(202, "Registration successful.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                // Capture detailed error information
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return new ResponseModel<bool>(500, $"Registration failed: {errorMessage}");
            }
        }

        public User GetUserByEmail(string email)
        {
            return _context.Users.FirstOrDefault(x => x.Email == email && x.IsActive == true);
        }

        public void UpdateUserPassword(int userId, string tempPassword)
        {
            tempPassword = PasswordHelper.HashPassword(tempPassword);
            var user = _context.Users.FirstOrDefault(x => x.UserId == userId);
            if (user != null && !string.IsNullOrWhiteSpace(tempPassword))
            {
                user.PasswordHash = tempPassword;
                //user.UpdatedOn = DateTime.UtcNow;
                _context.SaveChanges();
            }
        }
    }
}


