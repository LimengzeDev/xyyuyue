using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace YuYue.Common.DEncrypt
{
	// Token: 0x02000026 RID: 38
	public class DES3Encrypt
	{
		// Token: 0x060001FF RID: 511 RVA: 0x000130EC File Offset: 0x000112EC
		public static byte[] Des3EncodeCBC(byte[] key, byte[] iv, byte[] data)
		{
			byte[] result;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cStream = new CryptoStream(memoryStream, new TripleDESCryptoServiceProvider
				{
					Mode = CipherMode.CBC,
					Padding = PaddingMode.PKCS7
				}.CreateEncryptor(key, iv), CryptoStreamMode.Write);
				cStream.Write(data, 0, data.Length);
				cStream.FlushFinalBlock();
				byte[] ret = memoryStream.ToArray();
				cStream.Close();
				memoryStream.Close();
				result = ret;
			}
			catch (CryptographicException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0001315C File Offset: 0x0001135C
		public static byte[] Des3DecodeCBC(byte[] key, byte[] iv, byte[] data)
		{
			byte[] result;
			try
			{
				Stream stream = new CryptoStream(new MemoryStream(data), new TripleDESCryptoServiceProvider
				{
					Mode = CipherMode.CBC,
					Padding = PaddingMode.PKCS7
				}.CreateDecryptor(key, iv), CryptoStreamMode.Read);
				byte[] fromEncrypt = new byte[data.Length];
				stream.Read(fromEncrypt, 0, fromEncrypt.Length);
				result = fromEncrypt;
			}
			catch (CryptographicException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x000131BC File Offset: 0x000113BC
		public static byte[] Des3EncodeECB(byte[] key, byte[] iv, byte[] data)
		{
			byte[] result;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cStream = new CryptoStream(memoryStream, new TripleDESCryptoServiceProvider
				{
					Mode = CipherMode.ECB,
					Padding = PaddingMode.PKCS7
				}.CreateEncryptor(key, iv), CryptoStreamMode.Write);
				cStream.Write(data, 0, data.Length);
				cStream.FlushFinalBlock();
				byte[] ret = memoryStream.ToArray();
				cStream.Close();
				memoryStream.Close();
				result = ret;
			}
			catch (CryptographicException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0001322C File Offset: 0x0001142C
		public static byte[] Des3DecodeECB(byte[] key, byte[] iv, byte[] data)
		{
			byte[] result;
			try
			{
				Stream stream = new CryptoStream(new MemoryStream(data), new TripleDESCryptoServiceProvider
				{
					Mode = CipherMode.ECB,
					Padding = PaddingMode.PKCS7
				}.CreateDecryptor(key, iv), CryptoStreamMode.Read);
				byte[] fromEncrypt = new byte[data.Length];
				stream.Read(fromEncrypt, 0, fromEncrypt.Length);
				result = fromEncrypt;
			}
			catch (CryptographicException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0001328C File Offset: 0x0001148C
		public static string byteToHexStr(byte[] bytes)
		{
			string returnStr = "";
			if (bytes != null)
			{
				for (int i = 0; i < bytes.Length; i++)
				{
					returnStr += bytes[i].ToString("X2");
				}
			}
			return returnStr;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000132CC File Offset: 0x000114CC
		public static byte[] strToToHexByte(string hexString)
		{
			hexString = hexString.Replace(" ", "");
			if (hexString.Length % 2 != 0)
			{
				hexString += " ";
			}
			byte[] returnBytes = new byte[hexString.Length / 2];
			for (int i = 0; i < returnBytes.Length; i++)
			{
				returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
			}
			return returnBytes;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00013334 File Offset: 0x00011534
		public static string ToHex(string s, string charset, bool fenge)
		{
			if (s.Length % 2 != 0)
			{
				s += " ";
			}
			byte[] bytes = Encoding.GetEncoding(charset).GetBytes(s);
			string str = "";
			for (int i = 0; i < bytes.Length; i++)
			{
				str += string.Format("{0:X}", bytes[i]);
				if (fenge && i != bytes.Length - 1)
				{
					str += string.Format("{0}", ",");
				}
			}
			return str.ToLower();
		}

		// Token: 0x06000206 RID: 518 RVA: 0x000133BC File Offset: 0x000115BC
		public static string UnHex(string hex, string charset)
		{
			if (hex == null)
			{
				throw new ArgumentNullException("hex");
			}
			hex = hex.Replace(",", "");
			hex = hex.Replace("\n", "");
			hex = hex.Replace("\\", "");
			hex = hex.Replace(" ", "");
			if (hex.Length % 2 != 0)
			{
				hex += "20";
			}
			byte[] bytes = new byte[hex.Length / 2];
			for (int i = 0; i < bytes.Length; i++)
			{
				try
				{
					bytes[i] = byte.Parse(hex.Substring(i * 2, 2), NumberStyles.HexNumber);
				}
				catch
				{
					throw new ArgumentException("hex is not a valid hex number!", "hex");
				}
			}
			return Encoding.GetEncoding(charset).GetString(bytes);
		}
	}
}
