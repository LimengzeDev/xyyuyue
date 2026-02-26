using System;
using System.Security.Cryptography;
using System.Text;

namespace YuYue.Common.DEncrypt
{
	// Token: 0x02000028 RID: 40
	public class HashEncode
	{
		// Token: 0x0600020E RID: 526 RVA: 0x00013684 File Offset: 0x00011884
		public static string GetSecurity()
		{
			return HashEncode.HashEncoding(HashEncode.GetRandomValue());
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00013690 File Offset: 0x00011890
		public static string GetRandomValue()
		{
			return new Random().Next(1, int.MaxValue).ToString();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000136B8 File Offset: 0x000118B8
		public static string HashEncoding(string Security)
		{
			byte[] Message = new UnicodeEncoding().GetBytes(Security);
			byte[] array = new SHA512Managed().ComputeHash(Message);
			Security = "";
			foreach (byte o in array)
			{
				string str = Security;
				int num = (int)o;
				Security = str + num.ToString() + "O";
			}
			return Security;
		}
	}
}
