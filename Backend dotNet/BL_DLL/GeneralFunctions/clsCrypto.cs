using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using System.Security.Cryptography;


public class clsSmartCrypto
{
    //enum CryptoAction
    //{
    //    ActionEncrypt = 1,
    //    ActionDecrypt = 2
    //}

    //private static byte[] CreateKey(string strPassword)
    //{
    //    char[] chrData = strPassword.ToCharArray();
    //    int intLength = chrData.GetUpperBound(0);
    //    byte[] bytDataToHash = new byte[intLength + 1];

    //    for (int i = 0; i <= chrData.GetUpperBound(0); i++)
    //        bytDataToHash[i] = System.Convert.ToByte(Strings.Asc(chrData[i]));

    //    System.Security.Cryptography.SHA512Managed SHA512 = new System.Security.Cryptography.SHA512Managed();
    //    byte[] bytResult = SHA512.ComputeHash(bytDataToHash);
    //    byte[] bytKey = new byte[32];

    //    for (int i = 0; i <= 31; i++)
    //        bytKey[i] = bytResult[i];

    //    return bytKey;
    //}

    //private static byte[] CreateIV(string strPassword)
    //{
    //    char[] chrData = strPassword.ToCharArray();
    //    int intLength = chrData.GetUpperBound(0);
    //    byte[] bytDataToHash = new byte[intLength + 1];

    //    for (int i = 0; i <= chrData.GetUpperBound(0); i++)
    //        bytDataToHash[i] = System.Convert.ToByte(Strings.Asc(chrData[i]));

    //    System.Security.Cryptography.SHA512Managed SHA512 = new System.Security.Cryptography.SHA512Managed();
    //    byte[] bytResult = SHA512.ComputeHash(bytDataToHash);
    //    byte[] bytIV = new byte[16];

    //    for (int i = 32; i <= 47; i++)
    //        bytIV[i - 32] = bytResult[i];

    //    return bytIV;
    //}

    //private static void EncryptOrDecryptFile(string strInputFile, string strOutputFile, byte[] bytKey, byte[] bytIV, CryptoAction Direction)
    //{
    //    System.IO.FileStream fsInput;
    //    System.IO.FileStream fsOutput;

    //    try // In case of errors.
    //    {
    //        // Setup file streams to handle input and output.
    //        fsInput = new System.IO.FileStream(strInputFile, FileMode.Open, FileAccess.Read);
    //        fsOutput = new System.IO.FileStream(strOutputFile, FileMode.OpenOrCreate, FileAccess.Write);
    //        fsOutput.SetLength(0); // make sure fsOutput is empty

    //        // Declare variables for encrypt/decrypt process.
    //        byte[] bytBuffer = new byte[4097]; // holds a block of bytes for processing
    //        long lngBytesProcessed = 0; // running count of bytes processed
    //        long lngFileLength = fsInput.Length; // the input file's length
    //        int intBytesInCurrentBlock; // current bytes being processed
    //        CryptoStream csCryptoStream;
    //        // Declare your CryptoServiceProvider.
    //        System.Security.Cryptography.RijndaelManaged cspRijndael = new System.Security.Cryptography.RijndaelManaged();

    //        // Determine if ecryption or decryption and setup CryptoStream.
    //        switch (Direction)
    //        {
    //            case CryptoAction.ActionEncrypt:
    //                {
    //                    csCryptoStream = new CryptoStream(fsOutput, cspRijndael.CreateEncryptor(bytKey, bytIV), CryptoStreamMode.Write);
    //                    break;
    //                }

    //            case CryptoAction.ActionDecrypt:
    //                {
    //                    csCryptoStream = new CryptoStream(fsOutput, cspRijndael.CreateDecryptor(bytKey, bytIV), CryptoStreamMode.Write);
    //                    break;
    //                }
    //        }

    //        // Use While to loop until all of the file is processed.
    //        while (lngBytesProcessed < lngFileLength)
    //        {
    //            // Read file with the input filestream.
    //            intBytesInCurrentBlock = fsInput.Read(bytBuffer, 0, 4096);
    //            // Write output file with the cryptostream.
    //            csCryptoStream.Write(bytBuffer, 0, intBytesInCurrentBlock);
    //            // Update lngBytesProcessed
    //            lngBytesProcessed = lngBytesProcessed + System.Convert.ToInt64(intBytesInCurrentBlock);
    //        }

    //        // Close FileStreams and CryptoStream.
    //        csCryptoStream.Close();
    //        fsInput.Close();
    //        fsOutput.Close();
    //    }

    //    // If encrypting then delete the original unencrypted file.
    //    // If Direction = CryptoAction.ActionEncrypt Then
    //    // Dim fileOriginal As New FileInfo(strInputFile)
    //    // fileOriginal.Delete()
    //    // End If

    //    // If decrypting then delete the encrypted file.
    //    // If Direction = CryptoAction.ActionDecrypt Then
    //    // Dim fileEncrypted As New FileInfo(strInputFile)
    //    // fileEncrypted.Delete()
    //    // End If

    //    catch (Exception ex)
    //    {
    //        MsgBox(ex.Message);
    //        fsInput.Close();
    //        fsOutput.Close();
    //    }
    //}

    //private static byte[] EncryptOrDecryptString(byte[] strInputData, byte[] bytKey, byte[] bytIV, CryptoAction Direction)
    //{
    //    MemoryStream msStream = new MemoryStream();

    //    CryptoStream csCryptoStream;
    //    System.Security.Cryptography.RijndaelManaged cspRijndael = new System.Security.Cryptography.RijndaelManaged();
    //    switch (Direction)
    //    {
    //        case CryptoAction.ActionEncrypt:
    //            {
    //                csCryptoStream = new CryptoStream(msStream, cspRijndael.CreateEncryptor(bytKey, bytIV), CryptoStreamMode.Write);
    //                break;
    //            }

    //        case CryptoAction.ActionDecrypt:
    //            {
    //                csCryptoStream = new CryptoStream(msStream, cspRijndael.CreateDecryptor(bytKey, bytIV), CryptoStreamMode.Write);
    //                break;
    //            }
    //    }

    //    csCryptoStream.Write(strInputData, 0, strInputData.Length);
    //    csCryptoStream.FlushFinalBlock();

    //    byte[] ReturnData = msStream.ToArray();
    //    return ReturnData;

    //    csCryptoStream.Close();
    //    msStream.Close();
    //}

    //public static void EncryptFile(string strSourceFile, string strDestinationFile, string strPassword)
    //{
    //    byte[] bytKey;
    //    byte[] bytIV;

    //    bytKey = CreateKey(strPassword);
    //    bytIV = CreateIV(strPassword);
    //    EncryptOrDecryptFile(strSourceFile, strDestinationFile, bytKey, bytIV, CryptoAction.ActionEncrypt);
    //}

    //public static void DecryptFile(string strSourceFile, string strDestinationFile, string strPassword)
    //{
    //    byte[] bytKey;
    //    byte[] bytIV;
    //    bytKey = CreateKey(strPassword);
    //    bytIV = CreateIV(strPassword);
    //    EncryptOrDecryptFile(strSourceFile, strDestinationFile, bytKey, bytIV, CryptoAction.ActionDecrypt);
    //}

    //public static string EncryptString(string strInput, string strPassword)
    //{
    //    byte[] bytKey;
    //    byte[] bytIV;

    //    bytKey = CreateKey(strPassword);
    //    bytIV = CreateIV(strPassword);
    //    byte[] Bytes = System.Text.Encoding.Unicode.GetBytes(strInput);
    //    byte[] encryptedData = EncryptOrDecryptString(Bytes, bytKey, bytIV, CryptoAction.ActionEncrypt);
    //    return Convert.ToBase64String(encryptedData);
    //}

    //public static string DecryptString(string strInput, string strPassword)
    //{
    //    byte[] Bytes = Convert.FromBase64String(strInput);
    //    byte[] bytKey;
    //    byte[] bytIV;

    //    bytKey = CreateKey(strPassword);
    //    bytIV = CreateIV(strPassword);
    //    byte[] decryptedData = EncryptOrDecryptString(Bytes, bytKey, bytIV, CryptoAction.ActionDecrypt);
    //    return System.Text.Encoding.Unicode.GetString(decryptedData);
    //}

    //public static string EncryptDecryptString(string pValue, string pType = "E")
    //{
    //    if (pType == "E")
    //        return EncryptString(pValue, "yourkey*");
    //    else
    //        return DecryptString(pValue, "yourkey");
    //}

    //public static void EncryptPassword(string strPass)
    //{
    //    return EncryptString(strPass, "yourkey");
    //}

    //public static void DecryptPassword(string strPass)
    //{
    //    return DecryptString(strPass, "yourkey");
    //}

    //public static string EncryptQS(string strText)
    //{
    //    return EncryptString(strText, "yourkey").Replace("/", "key1").Replace("=", "key2").Replace("+", "add");
    //}

    //public static string DecryptQS(string strText)
    //{
    //    strText = strText.Replace("key2", "=");
    //    strText = strText.Replace("key1", "/");
    //    strText = strText.Replace("add", "+");
    //    return DecryptString(strText, "yourkey");
    //}
}
