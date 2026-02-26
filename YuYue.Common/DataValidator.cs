using System;
using System.Text.RegularExpressions;

namespace YuYue.Common
{
	// Token: 0x0200000C RID: 12
	public class DataValidator
	{
		// Token: 0x06000073 RID: 115 RVA: 0x000048F0 File Offset: 0x00002AF0
		protected DataValidator()
		{
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000048F8 File Offset: 0x00002AF8
		public static bool IsAreaCode(string input)
		{
			return DataValidator.IsNumber(input) && input.Length >= 3 && input.Length <= 5;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004919 File Offset: 0x00002B19
		public static bool IsDecimal(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[0-9]+(\\.[0-9]+)?$");
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004930 File Offset: 0x00002B30
		public static bool IsDecimalSign(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[+-]?[0-9]+(\\.[0-9]+)?$");
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004947 File Offset: 0x00002B47
		public static bool IsEmail(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$");
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000495E File Offset: 0x00002B5E
		public static bool IsIP(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input.Trim(), "^(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])$");
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000497A File Offset: 0x00002B7A
		public static bool IsNumber(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[0-9]+$");
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004991 File Offset: 0x00002B91
		public static bool IsNumberSign(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[+-]?[0-9]+$");
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000049A8 File Offset: 0x00002BA8
		public static bool IsPostCode(string input)
		{
			return DataValidator.IsNumber(input) && input.Length == 6;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000049BD File Offset: 0x00002BBD
		public static bool IsUrl(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^http(s)?://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?$", RegexOptions.IgnoreCase);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000049D5 File Offset: 0x00002BD5
		public static bool IsUrl2(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "((http|https|ftp):(\\/\\/|\\\\\\\\)((\\w)+[.]){1，}(net|com|cn|org|cc|tv|[0-9]{1，3})(((\\/[\\~]*|\\\\[\\~]*)(\\w)+)|[.](\\w)+)*(((([?](\\w)+){1}[=]*))*((\\w)+){1}([\\&](\\w)+[\\=](\\w)+)*)*)", RegexOptions.IgnoreCase);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000049F0 File Offset: 0x00002BF0
		public static bool IsUrl3(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return false;
			}
			if (input.Length >= 22)
			{
				return input.Substring(0, 22).ToLower().Equals("/user/topic_view.aspx?") || Regex.IsMatch(input, "http://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?", RegexOptions.IgnoreCase);
			}
			return Regex.IsMatch(input, "http://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?", RegexOptions.IgnoreCase);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004A48 File Offset: 0x00002C48
		public static bool IsValidId(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return false;
			}
			input = input.Replace("|", string.Empty).Replace(",", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).Trim();
			return !string.IsNullOrEmpty(input) && DataValidator.IsNumber(input);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004AB4 File Offset: 0x00002CB4
		public static bool IsValidUserName(string userName)
		{
			if (string.IsNullOrEmpty(userName))
			{
				return false;
			}
			if (userName.Length > 20)
			{
				return false;
			}
			if (userName.Trim().Length == 0)
			{
				return false;
			}
			if (userName.Trim(new char[]
			{
				'.'
			}).Length == 0)
			{
				return false;
			}
			string str = "\\/\"[]:|<>+=;,?*@";
			for (int i = 0; i < userName.Length; i++)
			{
				if (str.IndexOf(userName[i]) >= 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004B2A File Offset: 0x00002D2A
		public static bool CheckIDCard(string Id)
		{
			if (Id.Length == 18)
			{
				return DataValidator.CheckIDCard18(Id);
			}
			return Id.Length == 15 && DataValidator.CheckIDCard15(Id);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004B50 File Offset: 0x00002D50
		private static bool CheckIDCard18(string Id)
		{
			long i = 0L;
			if (!long.TryParse(Id.Remove(17), out i) || (double)i < Math.Pow(10.0, 16.0) || !long.TryParse(Id.Replace('x', '0').Replace('X', '0'), out i))
			{
				return false;
			}
			if ("11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91".IndexOf(Id.Remove(2)) == -1)
			{
				return false;
			}
			string s = Id.Substring(6, 8).Insert(6, "-").Insert(4, "-");
			DateTime time = default(DateTime);
			if (!DateTime.TryParse(s, out time))
			{
				return false;
			}
			string[] arrVarifyCode = "1,0,x,9,8,7,6,5,4,3,2".Split(new char[]
			{
				','
			});
			string[] Wi = "7,9,10,5,8,4,2,1,6,3,7,9,10,5,8,4,2".Split(new char[]
			{
				','
			});
			char[] Ai = Id.Remove(17).ToCharArray();
			int sum = 0;
			for (int j = 0; j < 17; j++)
			{
				sum += int.Parse(Wi[j]) * int.Parse(Ai[j].ToString());
			}
			int y = -1;
			Math.DivRem(sum, 11, out y);
			return !(arrVarifyCode[y] != Id.Substring(17, 1).ToLower());
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004C90 File Offset: 0x00002E90
		private static bool CheckIDCard15(string Id)
		{
			long i = 0L;
			if (!long.TryParse(Id, out i) || (double)i < Math.Pow(10.0, 14.0))
			{
				return false;
			}
			if ("11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91".IndexOf(Id.Remove(2)) == -1)
			{
				return false;
			}
			string s = Id.Substring(6, 6).Insert(4, "-").Insert(2, "-");
			DateTime time = default(DateTime);
			return DateTime.TryParse(s, out time);
		}
	}
}
