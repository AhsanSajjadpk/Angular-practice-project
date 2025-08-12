using System;
using System.IO;
using System.IO.Compression;
using System.Text;
namespace ERP_BLL.Classes
{
    public static class clsCompressionHelper
    {
        public static string CompressString(string text)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(text);

            using (var memoryStream = new MemoryStream())
            {
                // Write compressed data to memory stream
                using (var gzipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
                {
                    gzipStream.Write(inputBytes, 0, inputBytes.Length);
                }

                // Reset position and read compressed data
                memoryStream.Position = 0;
                byte[] compressedData = new byte[memoryStream.Length];
                memoryStream.Read(compressedData, 0, compressedData.Length);

                // Add 4 bytes at the beginning to store original data length
                byte[] gZipBuffer = new byte[compressedData.Length + 4];
                Buffer.BlockCopy(BitConverter.GetBytes(inputBytes.Length), 0, gZipBuffer, 0, 4);
                Buffer.BlockCopy(compressedData, 0, gZipBuffer, 4, compressedData.Length);

                return Convert.ToBase64String(gZipBuffer);
            }
        }

        public static string DecompressString(string compressedText)
        {
            if (string.IsNullOrWhiteSpace(compressedText))
                return string.Empty;

            byte[] gZipBuffer = Convert.FromBase64String(compressedText);

            // Extract original data length from the first 4 bytes
            int dataLength = BitConverter.ToInt32(gZipBuffer, 0);

            using (var memoryStream = new MemoryStream())
            {
                // Write only the compressed portion (excluding the first 4 bytes)
                memoryStream.Write(gZipBuffer, 4, gZipBuffer.Length - 4);
                memoryStream.Position = 0;

                byte[] buffer = new byte[dataLength];

                using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
                {
                    gZipStream.Read(buffer, 0, buffer.Length);
                }

                return Encoding.UTF8.GetString(buffer);
            }
        }
    }
}
