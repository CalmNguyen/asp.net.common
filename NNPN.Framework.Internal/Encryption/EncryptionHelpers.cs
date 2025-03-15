using System.Security.Cryptography;
using System.Text;

namespace NNPN.Framework.Internal.Encryption
{
    /// <summary>
    /// Encryption helpers
    /// </summary>
    /// <author>trungnguyen</author>
    /// <created>24/06/2024 16:27</created>
    public sealed partial class EncryptionHelpers
    {
        public static string GenerateString(int sizeStr)
        {
            var random = new Random((int)DateTime.Now.Ticks);//thanks to McAden
            StringBuilder builder = new StringBuilder();
            char ch;
            for (int i = 0; i < sizeStr; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }

            return builder.ToString();
        }

        public static string GetUniqueKey(int maxSize)
        {
            char[] chars = new char[62];
            chars =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
            byte[] data = new byte[1];
            using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetNonZeroBytes(data);
                data = new byte[maxSize];
                crypto.GetNonZeroBytes(data);
            }
            StringBuilder result = new StringBuilder(maxSize);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }
            return result.ToString();
        }

        public static string GenerateNonce()
        {
            Random random = new Random();
            return random.Next(123400, 9999999).ToString();
        }

        public static string EncryptRSACatch(string inputStr, string base64Publickey)
        {
            bool isSuccess = true;
            return EncryptRSACatch(inputStr, base64Publickey, ref isSuccess);
        }

        public static string EncryptRSACatch(string inputStr, string base64Publickey, ref bool isSuccess)
        {
            string encryptStr = string.Empty;
            try
            {
                encryptStr = EncryptRSA(inputStr, base64Publickey);
                isSuccess = true;
            }
            catch
            {
                isSuccess = false;
            }
            return encryptStr;
        }

        public static string EncryptRSA(string inputStr, string base64Publickey)
        {
            var localRsa = new RSACryptoServiceProvider();
            string decodeRSA = Base64Decode(base64Publickey);
            localRsa.FromXmlString(decodeRSA);
            byte[] encMessage = null;
            encMessage = localRsa.Encrypt(Encoding.UTF8.GetBytes(inputStr), false);
            return Convert.ToBase64String(encMessage);
        }

        public static string DecryptRSACatch(string inputStr, string base64Publickey)
        {
            bool isSuccess = true;
            return DecryptRSACatch(inputStr, base64Publickey, ref isSuccess);
        }

        public static string DecryptRSACatch(string inputStr, string base64Publickey, ref bool isSuccess)
        {
            string decryptStr = string.Empty;
            try
            {
                decryptStr = DecryptRSA(inputStr, base64Publickey);
                isSuccess = true;
            }
            catch
            {
                isSuccess = false;
            }
            return decryptStr;
        }

        public static string DecryptRSA(string inputStr, string base64Publickey)
        {
            inputStr = inputStr.Replace(" ", "+");
            int mod4 = inputStr.Length % 4;
            if (mod4 > 0)
            {
                inputStr += new string('=', 4 - mod4);
            }
            byte[] decMessage = Convert.FromBase64String(inputStr);

            var localRsa = new RSACryptoServiceProvider();
            localRsa.FromXmlString(Base64Decode(base64Publickey));
            byte[] messag = localRsa.Decrypt(decMessage, false);
            return Encoding.UTF8.GetString(messag).Replace("\u0000", "");
        }
        public static string Base64DecodePublicUrl(string data)
        {
            try
            {
                int mod4 = data.Length % 4;
                if (mod4 > 0)
                {
                    data += new string('=', 4 - mod4);
                }
                var encoder = new UTF8Encoding();
                System.Text.Decoder utf8Decode = encoder.GetDecoder();

                byte[] todecode_byte = Convert.FromBase64String(data);
                int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
                char[] decoded_char = new char[charCount];
                utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
                string result = new String(decoded_char);
                return result;
            }
            catch (Exception e)
            {
                throw new Exception("Error in base64Decode" + e.Message);
            }
        }
        public static string Base64Encode(string data)
        {
            try
            {
                byte[] encData_byte = new byte[data.Length];
                encData_byte = System.Text.Encoding.UTF8.GetBytes(data);
                string encodedData = Convert.ToBase64String(encData_byte);
                return encodedData;
            }
            catch (Exception e)
            {
                throw new Exception("Error in base64Encode" + e.Message);
            }
        }

        public static string Base64Decode(string data)
        {
            try
            {
                var encoder = new UTF8Encoding();
                System.Text.Decoder utf8Decode = encoder.GetDecoder();

                byte[] todecode_byte = Convert.FromBase64String(data);
                int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
                char[] decoded_char = new char[charCount];
                utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
                string result = new String(decoded_char);
                return result;
            }
            catch (Exception e)
            {
                throw new Exception("Error in base64Decode" + e.Message);
            }
        }

        public static string GetMD5Hash(string text)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));

            byte[] result = md5.Hash;

            StringBuilder strBuilder = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                strBuilder.Append(result[i].ToString("x2"));
            }

            return strBuilder.ToString();
        }

        public static string GetMd5Hash(MD5 md5Hash, string input)
        {
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            StringBuilder sBuilder = new StringBuilder();

            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            return sBuilder.ToString();
        }

        public static bool VerifyMd5Hash(MD5 md5Hash, string input, string hash)
        {
            string hashOfInput = GetMd5Hash(md5Hash, input);

            StringComparer comparer = StringComparer.OrdinalIgnoreCase;

            if (0 == comparer.Compare(hashOfInput, hash))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region password encryption

        public static string PasswordEncrypt(string data, string key)
        {
            byte[] iv = null;
            byte[] bytes = Encoding.UTF8.GetBytes(Padding(data));
            byte[] buffer3 = Encoding.UTF8.GetBytes(key);
            byte[] b = Des3Encrypt(bytes, buffer3, iv);
            return Byte2Hex(b);
        }

        public static byte[] Des3Encrypt(byte[] data, byte[] key, byte[] iv)
        {
            byte[] buffer = new byte[0];
            try
            {
                TripleDES edes = TripleDES.Create();
                if (iv != null)
                {
                    edes.IV = iv;
                }
                edes.Key = key;
                edes.Mode = CipherMode.ECB;
                edes.Padding = PaddingMode.None;
                return edes.CreateEncryptor().TransformFinalBlock(data, 0, data.Length);
            }
            catch (CryptographicException)
            {
                //logger.ErrorFormat("A Cryptographic error occurred: {0}", new object[] { exception.Message });
            }
            return buffer;
        }

        public static string Padding(string str)
        {
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(str);
                int num = 8 - (bytes.Length % 8);
                byte[] destinationArray = new byte[bytes.Length + num];
                Array.Copy(bytes, destinationArray, bytes.Length);
                for (int i = bytes.Length; i < destinationArray.Length; i++)
                {
                    destinationArray[i] = 0;
                }
                return Encoding.UTF8.GetString(destinationArray);
            }
            catch (Exception)
            {
                //logger.Error("Crypter.padding UnsupportedEncodingException", exception);
            }
            return null;
        }

        public static string Byte2Hex(byte[] b)
        {
            string str = "";
            string str2 = "";
            for (int i = 0; i < b.Length; i++)
            {
                str2 = Convert.ToString((int)(b[i] & 0xff), 0x10);
                if (str2.Length == 1)
                {
                    str = str + "0" + str2;
                }
                else
                {
                    str = str + str2;
                }
                if (i < (b.Length - 1))
                {
                    str = str ?? "";
                }
            }
            return str.ToUpper();
        }

        #endregion password encryption
    }
}