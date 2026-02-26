using System;
using System.Web.Security;

namespace YuYue.Common.DEncrypt
{
	// Token: 0x02000029 RID: 41
	public class MD5Encrypt
	{
		// Token: 0x06000212 RID: 530 RVA: 0x00013716 File Offset: 0x00011916
		public static string MD5_32(string original)
		{
			return FormsAuthentication.HashPasswordForStoringInConfigFile(original, "MD5").ToLower();
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00013728 File Offset: 0x00011928
		public static string MD5_16(string original)
		{
			return MD5Encrypt.MD5_32(original).Substring(8, 16);
		}
	}
}
