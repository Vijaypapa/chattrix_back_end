namespace TLAB.Domain.Models.RequestModel
{
    public class AuthResponseModel
    {
        public string GuidId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? AccessToken { get; set; } = null;
        public string? RefreshToken { get; set; } = null;

        #region DevNotes:
        //1. Access Token
        //A JWT(JSON Web Token) used to authenticate API requests.
        //Contains user details like ID, roles, expiration time, etc.
        //Has a short expiration time(e.g., 15-30 minutes) for security.
        //Once expired, the user cannot access protected resources.

        //2. Refresh Token
        //A long-lived token stored securely(e.g., in the database).
        //Used to get a new Access Token without asking the user to log in again.
        //Typically valid for days or weeks(e.g., 7 days or 30 days).
        //Not sent with every request like the access token.
        #endregion
    }
}
