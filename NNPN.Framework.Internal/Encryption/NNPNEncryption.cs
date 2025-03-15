using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace NNPN.Framework.Internal.Encryption
{
    /// <summary>
    /// Encryption with RijndaelManaged
    /// </summary>
    
    public class NNPNEncryption
    {
        public const string passPhrase = "@nHG3eky(-@abcd@-)$TrungNguy@n!";   // can be any string.
        public const string hashAlgorithm = "SHA1";                 // can be "MD5". Hàm băm key
        public const int passwordIterations = 2;                    // can be any number
        public const string initVector = "13f8anh48ageeky1";        // must be 16 bytes
        public const int keySize = 256;                             // can be 192 or 128


        public static string EncryptToString(string plainText, string saltKey)
        {
            return Convert.ToBase64String(Encrypt(plainText, saltKey));
        }

        public static byte[] Encrypt(string plainText, string saltKey)
        {
            return Encrypt(Encoding.ASCII.GetBytes(plainText), "@nHG3eky(-@abcd@-)$Tu@n@nh!", saltKey, "SHA1", 2, "13f8anh48ageeky1", 256);
        }

        public static byte[] Encrypt(byte[] plainTextBytes, string saltKey)
        {
            return Encrypt(plainTextBytes, "@nHG3eky(-@abcd@-)$Tu@n@nh!", saltKey, "SHA1", 2, "13f8anh48ageeky1", 256);
        }

        public static byte[] Encrypt(byte[] plainTextBytes, string passPhrase, string saltKey, string hashAlgorithm, int passwordIterations, string initVector, int keySize)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(initVector);
            byte[] bytes2 = Encoding.ASCII.GetBytes(saltKey);
            byte[] bytes3 = new PasswordDeriveBytes(passPhrase, bytes2, hashAlgorithm, passwordIterations).GetBytes(keySize / 8);
            ICryptoTransform transform = new RijndaelManaged
            {
                Mode = CipherMode.CBC
            }.CreateEncryptor(bytes3, bytes);
            MemoryStream memoryStream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
            cryptoStream.FlushFinalBlock();
            byte[] result = memoryStream.ToArray();
            memoryStream.Close();
            cryptoStream.Close();
            return result;
        }

        public static string DecryptToString(string cipherText, string saltKey)
        {
            return Encoding.ASCII.GetString(Decrypt(cipherText, saltKey));
        }

        public static byte[] Decrypt(string cipherText, string saltKey)
        {
            return Decrypt(Convert.FromBase64String(cipherText), "@nHG3eky(-@abcd@-)$Tu@n@nh!", saltKey, "SHA1", 2, "13f8anh48ageeky1", 256);
        }

        public static byte[] Decrypt(byte[] cipher, string saltKey)
        {
            return Decrypt(cipher, "@nHG3eky(-@abcd@-)$Tu@n@nh!", saltKey, "SHA1", 2, "13f8anh48ageeky1", 256);
        }

        public static byte[] Decrypt(byte[] cipherTextBytes, string passPhrase, string saltKey, string hashAlgorithm, int passwordIterations, string initVector, int keySize)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(initVector);
            byte[] bytes2 = Encoding.ASCII.GetBytes(saltKey);
            byte[] bytes3 = new PasswordDeriveBytes(passPhrase, bytes2, hashAlgorithm, passwordIterations).GetBytes(keySize / 8);
            ICryptoTransform transform = new RijndaelManaged
            {
                Mode = CipherMode.CBC
            }.CreateDecryptor(bytes3, bytes);
            MemoryStream memoryStream = new MemoryStream(cipherTextBytes);
            CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read);
            byte[] array = new byte[cipherTextBytes.Length];
            int count = cryptoStream.Read(array, 0, array.Length);
            memoryStream.Close();
            cryptoStream.Close();
            return array.Take(count).ToArray();
        }

        public static string GenerateString(int sizeStr)
        {
            Random random = new Random((int)DateTime.Now.Ticks);
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < sizeStr; i++)
            {
                char value = Convert.ToChar(Convert.ToInt32(Math.Floor(26.0 * random.NextDouble() + 65.0)));
                stringBuilder.Append(value);
            }

            return stringBuilder.ToString();
        }

        public static string GetUniqueKey(int maxSize)
        {
            char[] array = new char[62];
            array = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
            byte[] array2 = new byte[1];
            using (RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider())
            {
                rNGCryptoServiceProvider.GetNonZeroBytes(array2);
                array2 = new byte[maxSize];
                rNGCryptoServiceProvider.GetNonZeroBytes(array2);
            }

            StringBuilder stringBuilder = new StringBuilder(maxSize);
            byte[] array3 = array2;
            foreach (byte b in array3)
            {
                stringBuilder.Append(array[b % array.Length]);
            }

            return stringBuilder.ToString();
        }

        public static string GenerateNonce()
        {
            return new Random().Next(123400, 9999999).ToString();
        }

        public static string EncryptRSACatch(string inputStr, string base64Publickey)
        {
            bool isSuccess = true;
            return EncryptRSACatch(inputStr, base64Publickey, ref isSuccess);
        }

        public static string EncryptRSACatch(string inputStr, string base64Publickey, ref bool isSuccess)
        {
            string result = string.Empty;
            try
            {
                result = EncryptRSA(inputStr, base64Publickey);
                isSuccess = true;
            }
            catch
            {
                isSuccess = false;
            }

            return result;
        }

        public static string EncryptRSA(string inputStr, string base64Publickey)
        {
            RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
            string xmlString = Base64Decode(base64Publickey);
            rSACryptoServiceProvider.FromXmlString(xmlString);
            return Convert.ToBase64String(rSACryptoServiceProvider.Encrypt(Encoding.UTF8.GetBytes(inputStr), fOAEP: false));
        }

        public static string DecryptRSACatch(string inputStr, string base64Publickey)
        {
            bool isSuccess = true;
            return DecryptRSACatch(inputStr, base64Publickey, ref isSuccess);
        }

        public static string DecryptRSACatch(string inputStr, string base64Publickey, ref bool isSuccess)
        {
            string result = string.Empty;
            try
            {
                result = DecryptRSA(inputStr, base64Publickey);
                isSuccess = true;
            }
            catch
            {
                isSuccess = false;
            }

            return result;
        }

        public static string DecryptRSA(string inputStr, string base64Publickey)
        {
            inputStr = inputStr.Replace(" ", "+");
            int num = inputStr.Length % 4;
            if (num > 0)
            {
                inputStr += new string('=', 4 - num);
            }

            byte[] rgb = Convert.FromBase64String(inputStr);
            RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
            rSACryptoServiceProvider.FromXmlString(Base64Decode(base64Publickey));
            byte[] bytes = rSACryptoServiceProvider.Decrypt(rgb, fOAEP: false);
            return Encoding.UTF8.GetString(bytes).Replace("\0", "");
        }

        public static string Base64Encode(string data)
        {
            try
            {
                _ = new byte[data.Length];
                return Convert.ToBase64String(Encoding.UTF8.GetBytes(data));
            }
            catch (Exception ex)
            {
                throw new Exception("Error in base64Encode" + ex.Message);
            }
        }

        public static string Base64Decode(string data)
        {
            try
            {
                Decoder decoder = new UTF8Encoding().GetDecoder();
                byte[] array = Convert.FromBase64String(data);
                char[] array2 = new char[decoder.GetCharCount(array, 0, array.Length)];
                decoder.GetChars(array, 0, array.Length, array2, 0);
                return new string(array2);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in base64Decode" + ex.Message);
            }
        }

        public static string GetMD5Hash(string text)
        {
            MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
            mD5CryptoServiceProvider.ComputeHash(Encoding.ASCII.GetBytes(text));
            byte[] hash = mD5CryptoServiceProvider.Hash;
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                stringBuilder.Append(hash[i].ToString("x2"));
            }

            return stringBuilder.ToString();
        }

        public static string GetMD5Hash(MD5 md5Hash, string input)
        {
            byte[] array = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < array.Length; i++)
            {
                stringBuilder.Append(array[i].ToString("x2"));
            }

            return stringBuilder.ToString();
        }

        public static bool VerifyMD5Hash(MD5 md5Hash, string input, string hash)
        {
            string mD5Hash = GetMD5Hash(md5Hash, input);
            StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
            if (ordinalIgnoreCase.Compare(mD5Hash, hash) == 0)
            {
                return true;
            }

            return false;
        }

        public static byte[] HashPassword(string password)
        {
            MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
            UTF8Encoding uTF8Encoding = new UTF8Encoding();
            return mD5CryptoServiceProvider.ComputeHash(uTF8Encoding.GetBytes(password));
        }

        public static string GenerateSHA512String(string inputString)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(inputString);
            using SHA512 sHA = new SHA512Managed();
            return GetStringFromHash(sHA.ComputeHash(bytes));
        }

        private static string GetStringFromHash(byte[] hash)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                stringBuilder.Append(hash[i].ToString("X2"));
            }

            return stringBuilder.ToString();
        }
    }
}