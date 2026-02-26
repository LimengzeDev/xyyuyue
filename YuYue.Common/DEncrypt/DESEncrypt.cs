using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;

namespace YuYue.Common.DEncrypt
{
	// Token: 0x02000027 RID: 39
	public class DESEncrypt
	{
		// Token: 0x06000209 RID: 521 RVA: 0x000134AC File Offset: 0x000116AC
		public static string Encrypt(string Text)
		{
			return DESEncrypt.Encrypt(Text, "xueyun");
		}

		// Token: 0x0600020A RID: 522 RVA: 0x000134BC File Offset: 0x000116BC
		public static string Encrypt(string Text, string sKey)
		{
			if (Text == null)
			{
				return null;
			}
			DESCryptoServiceProvider des = new DESCryptoServiceProvider();
			byte[] inputByteArray = Encoding.Default.GetBytes(Text);
			des.Key = Encoding.ASCII.GetBytes(FormsAuthentication.HashPasswordForStoringInConfigFile(sKey, "md5").Substring(0, 8));
			des.IV = Encoding.ASCII.GetBytes(FormsAuthentication.HashPasswordForStoringInConfigFile(sKey, "md5").Substring(0, 8));
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, des.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(inputByteArray, 0, inputByteArray.Length);
			cryptoStream.FlushFinalBlock();
			StringBuilder ret = new StringBuilder();
			foreach (byte b in memoryStream.ToArray())
			{
				ret.AppendFormat("{0:X2}", b);
			}
			return ret.ToString();
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00013583 File Offset: 0x00011783
		public static string Decrypt(string Text)
		{
			return DESEncrypt.Decrypt(Text, "xueyun");
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00013590 File Offset: 0x00011790
		public static string Decrypt(string Text, string sKey)
		{
			string result;
			try
			{
				if (Text == null)
				{
					result = null;
				}
				else
				{
					DESCryptoServiceProvider des = new DESCryptoServiceProvider();
					int len = Text.Length / 2;
					byte[] inputByteArray = new byte[len];
					for (int x = 0; x < len; x++)
					{
						int i = Convert.ToInt32(Text.Substring(x * 2, 2), 16);
						inputByteArray[x] = (byte)i;
					}
					des.Key = Encoding.ASCII.GetBytes(FormsAuthentication.HashPasswordForStoringInConfigFile(sKey, "md5").Substring(0, 8));
					des.IV = Encoding.ASCII.GetBytes(FormsAuthentication.HashPasswordForStoringInConfigFile(sKey, "md5").Substring(0, 8));
					MemoryStream ms = new MemoryStream();
					CryptoStream cryptoStream = new CryptoStream(ms, des.CreateDecryptor(), CryptoStreamMode.Write);
					cryptoStream.Write(inputByteArray, 0, inputByteArray.Length);
					cryptoStream.FlushFinalBlock();
					result = Encoding.Default.GetString(ms.ToArray());
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}
	}
}
