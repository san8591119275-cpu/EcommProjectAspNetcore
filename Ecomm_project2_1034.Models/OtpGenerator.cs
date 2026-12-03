using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.Models
{
    public class OtpGenerator
    {
        public static string GenerateOtp(int length = 6)
        {
            var randomNumber = new byte[length];
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                rng.GetBytes(randomNumber);
            }
            var otp = "";
            foreach (var byteValue in randomNumber)
            {
                otp += (byteValue % 10).ToString();
            }
            return otp;
        }
    }
}
