using Chattrix.Domain.Common.Helper;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TLAB.Domain.Models.RequestModel
{
    public class AuthRequestModel
    {
        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        public string PasswordHash => PasswordHelper.HashPassword(Password);

        public string? IPAddress { get; set; } = null;

        public bool IsRememberMe { get; set; } = false;

        public AuthRequestModel()
        {
        }

        // Method to set the IP address from HttpContext
        public void SetIpAddress(HttpContext context)
        {
            if (context == null)
            {
                //IPAddress = "IP Address not available";
                IPAddress = "0.0.0.0";
                return;
            }

            var forwardedHeader = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedHeader))
            {
                IPAddress = forwardedHeader.Split(',').First().Trim();
                return;
            }

            var ip = context.Connection.RemoteIpAddress;
            if (ip == null)
            {
                //IPAddress = "IP Address not available";
                IPAddress = "0.0.0.0";
                return;
            }

            // Convert IPv6 to IPv4 if needed
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
            {
                ip = System.Net.Dns.GetHostEntry(ip).AddressList
                    .FirstOrDefault(x => x.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork) ?? ip;
            }

            IPAddress = ip.ToString();
        }
    }
}
