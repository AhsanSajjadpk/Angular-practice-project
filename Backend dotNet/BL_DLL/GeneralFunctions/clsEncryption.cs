using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Protocols;
using System.Configuration;
using Microsoft.Extensions.Options;
using MODELS_DLL.Models;


namespace BL_DLL.General
{
    public  class clsEncryption
    {
        private  readonly Aes aesPass;
        private  readonly Aes aesString;
        private  readonly Aes aesQS;
        private  readonly IOptions<EncryptionSettings> options;

      
        public clsEncryption(IOptions<EncryptionSettings> options)
        {
            var settings = options.Value;

            aesPass = Aes.Create();
            aesPass.Key = Convert.FromBase64String(settings.AesPassKey);
            aesPass.IV = Convert.FromBase64String(settings.AesPassIV);

            aesString = Aes.Create();
            aesString.Key = Convert.FromBase64String(settings.AesStringKey);
            aesString.IV = Convert.FromBase64String(settings.AesStringIV);

            aesQS = Aes.Create();
            aesQS.Key = Convert.FromBase64String(settings.AesQSKey);
            aesQS.IV = Convert.FromBase64String(settings.AesQSIV);
        }

        // Password encryption
        public byte[] EncryptPass(string plainText)
        {
            return EncryptToBytes(plainText, aesPass.Key, aesPass.IV);
        }

        public string DecryptPass(byte[] cipherData)
        {
            return DecryptToString(cipherData, aesPass.Key, aesPass.IV);
        }

        // General string encryption
        public  byte[] EncryptString(string plainText)
        {
            return EncryptToBytes(plainText, aesString.Key, aesString.IV);
        }
        public string DecryptString(string strInput, string strPassword)
        {
            byte[] bytes = Convert.FromBase64String(strInput);
            byte[] key = CreateKey(strPassword);
            byte[] iv = CreateIV(strPassword);
            byte[] decryptedData = EncryptOrDecryptString(bytes, key, iv, CryptoAction.ActionDecrypt);
            return Encoding.Unicode.GetString(decryptedData);
        }

        public  string DecryptString(byte[] cipherData)
        {
            return DecryptToString(cipherData, aesString.Key, aesString.IV);
        }

        // Query string encryption
        public  byte[] EncryptQS(string plainText)
        {
            return EncryptToBytes(plainText, aesQS.Key, aesQS.IV);
        }

        public  string DecryptQS(byte[] cipherData)
        {
            return DecryptToString(cipherData, aesQS.Key, aesQS.IV);
        }

        // Utility: string to encrypted byte array
        private  byte[] EncryptToBytes(string plainText, byte[] key, byte[] iv)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                aesAlg.IV = iv;
                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, aesAlg.CreateEncryptor(), CryptoStreamMode.Write))
                using (StreamWriter sw = new StreamWriter(cs))
                {
                    sw.Write(plainText);
                    sw.Close();
                    return ms.ToArray();
                }
            }
        }

        // Utility: byte array to decrypted string
        private  string DecryptToString(byte[] cipherData, byte[] key, byte[] iv)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                aesAlg.IV = iv;
                using (MemoryStream ms = new MemoryStream(cipherData))
                using (CryptoStream cs = new CryptoStream(ms, aesAlg.CreateDecryptor(), CryptoStreamMode.Read))
                using (StreamReader sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        public  string EncryptPassword(string strPass)
        {
            return EncryptString(strPass, "yourkey");
        }
        public  string EncryptString(string strInput, string strPassword)
        {
            byte[] key = CreateKey(strPassword);
            byte[] iv = CreateIV(strPassword);

            byte[] inputBytes = Encoding.Unicode.GetBytes(strInput);
            byte[] encryptedData = EncryptOrDecryptString(inputBytes, key, iv, CryptoAction.ActionEncrypt);

            return Convert.ToBase64String(encryptedData);
        }
        public  string EncryptDecryptString(string value, string type = "E")
        {
            string result = "";
            if (type == "E")
            {
                result = EncryptString(value, "U5QUcjaycsfvnlfgfs4Hvw");
                result = result.Replace("==", "system");
                result = result.Replace("+", "plus");
                result = result.Replace("/", "key");
                //return EncryptString(value, "U5QUcjaycsfvnlfgfs4Hvw");
            }
            else
            {
                result = value.Replace("system", "==");
                result = result.Replace("plus", "+");
                result = result.Replace("key", "/");
                result = DecryptString(result, "U5QUcjaycsfvnlfgfs4Hvw");
                //return DecryptString(value, "U5QUcjaycsfvnlfgfs4Hvw");
            }

            return result;
        }


        public  byte[] CreateKey(string password)
        {
            char[] charData = password.ToCharArray();
            byte[] dataToHash = new byte[charData.Length];

            for (int i = 0; i < charData.Length; i++)
            {
                dataToHash[i] = (byte)charData[i]; // Same as VB's Asc(char)
            }

            using (var sha512 = SHA512.Create())
            {
                byte[] hashResult = sha512.ComputeHash(dataToHash);

                byte[] key = new byte[32];
                for (int i = 0; i < 32; i++)
                {
                    key[i] = hashResult[i];
                }

                return key;
            }
        }
        public enum CryptoAction
        {
            ActionEncrypt,
            ActionDecrypt
        }

        public  byte[] EncryptOrDecryptString(byte[] inputData, byte[] key, byte[] iv, CryptoAction direction)
        {
            using (var msStream = new MemoryStream())
            using (var rijndael = new RijndaelManaged())
            {
                CryptoStream csCryptoStream;

                if (direction == CryptoAction.ActionEncrypt)
                {
                    csCryptoStream = new CryptoStream(msStream,
                        rijndael.CreateEncryptor(key, iv),
                        CryptoStreamMode.Write);
                }
                else // ActionDecrypt
                {
                    csCryptoStream = new CryptoStream(msStream,
                        rijndael.CreateDecryptor(key, iv),
                        CryptoStreamMode.Write);
                }

                csCryptoStream.Write(inputData, 0, inputData.Length);
                csCryptoStream.FlushFinalBlock();

                return msStream.ToArray();
            }
        }


        public  byte[] CreateIV(string password)
        {
            char[] charData = password.ToCharArray();
            byte[] dataToHash = new byte[charData.Length];

            for (int i = 0; i < charData.Length; i++)
            {
                dataToHash[i] = (byte)charData[i]; // Same as Asc() in VB
            }

            using (var sha512 = SHA512.Create())
            {
                byte[] hashResult = sha512.ComputeHash(dataToHash);

                byte[] iv = new byte[16];
                for (int i = 32; i < 48; i++)
                {
                    iv[i - 32] = hashResult[i];
                }

                return iv;
            }
        }

    }
}
