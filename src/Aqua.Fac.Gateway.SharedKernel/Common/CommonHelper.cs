using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Aqua.Fac.Gateway.SharedKernel.Common
{
    public static partial class CommonHelper
    {
        public static string GeneratePerformanceId()
        {
            // Get the current date and time in the format 'yyyyMMddHHmmss'
            string dateTimeString = DateTime.Now.ToString("yyyyMMddHHmmss");

            // Generate a random GUID
            Guid guid = Guid.NewGuid();

            // Convert the GUID to a byte array
            byte[] guidBytes = guid.ToByteArray();

            // Use MD5 to hash the GUID bytes
            using (MD5 md5 = MD5.Create())
            {
                byte[] hashBytes = md5.ComputeHash(guidBytes);
                string hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

                // Take the first 18 characters of the hash string
                string performanceId = dateTimeString + hashString.Substring(0, 18);

                return performanceId;
            }
        }
    }
}
