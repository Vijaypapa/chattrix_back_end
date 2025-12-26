using System.Text;

namespace Chattrix.Domain.Utilities
{
    public static class PasswordHash
    {
        public static string PassHash(string aPassword)
        {
            try
            {
                byte[] Byte = Encoding.Default.GetBytes(aPassword);
                //return BitConverter.ToString(lSHA.ComputeHash(Byte)).Replace("-", "");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return aPassword;
            }

        }
    }
}
