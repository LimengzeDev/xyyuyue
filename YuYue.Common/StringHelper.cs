using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace YuYue.Common
{
	// Token: 0x0200001D RID: 29
	public class StringHelper
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x00009F25 File Offset: 0x00008125
		public static void AppendString(StringBuilder sb, string append)
		{
			StringHelper.AppendString(sb, append, ",");
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00009F33 File Offset: 0x00008133
		public static void AppendString(StringBuilder sb, string append, string split)
		{
			if (sb.Length == 0)
			{
				sb.Append(append);
				return;
			}
			sb.Append(split);
			sb.Append(append);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00009F58 File Offset: 0x00008158
		public static string Base64StringDecode(string input)
		{
			byte[] bytes = Convert.FromBase64String(input);
			return Encoding.UTF8.GetString(bytes);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00009F77 File Offset: 0x00008177
		public static string Base64StringEncode(string input)
		{
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00009F8C File Offset: 0x0000818C
		public static string CollectionFilter(string conStr, string tagName, int filterType)
		{
			switch (filterType)
			{
			case 1:
				return Regex.Replace(conStr, "<" + tagName + "([^>])*>", string.Empty, RegexOptions.IgnoreCase);
			case 2:
				return Regex.Replace(conStr, string.Concat(new string[]
				{
					"<",
					tagName,
					"([^>])*>.*?</",
					tagName,
					"([^>])*>"
				}), string.Empty, RegexOptions.IgnoreCase);
			case 3:
				return Regex.Replace(Regex.Replace(conStr, "<" + tagName + "([^>])*>", string.Empty, RegexOptions.IgnoreCase), "</" + tagName + "([^>])*>", string.Empty, RegexOptions.IgnoreCase);
			default:
				return conStr;
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000A044 File Offset: 0x00008244
		public static string CopyString(string returnStr)
		{
			if (!returnStr.Contains("－复制"))
			{
				return returnStr + "－复制";
			}
			if (!returnStr.Contains("－复制("))
			{
				return returnStr + "(2)";
			}
			if (new Regex("^.*[/－]复制[/(](\\d)+[/)]$").IsMatch(returnStr))
			{
				return StringHelper.CopyStringNum(returnStr.Remove(returnStr.Length - 1)) + ")";
			}
			return returnStr + "－复制";
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000A0C0 File Offset: 0x000082C0
		public static string CopyStringNum(string returnStr)
		{
			int length = 0;
			for (int i = 0; i < returnStr.Length; i++)
			{
				if (char.IsDigit(returnStr[i]))
				{
					length++;
				}
				else
				{
					length = 0;
				}
			}
			if (length == 0)
			{
				return returnStr + "1";
			}
			int num2 = DataConverter.CLng(returnStr.Substring(returnStr.Length - length, length)) + 1;
			return returnStr.Remove(returnStr.Length - length, length) + num2.ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000A140 File Offset: 0x00008340
		public static string DecodeIP(long ip)
		{
			return string.Concat(new string[]
			{
				(ip >> 24 & 255L).ToString(CultureInfo.CurrentCulture),
				".",
				(ip >> 16 & 255L).ToString(CultureInfo.CurrentCulture),
				".",
				(ip >> 8 & 255L).ToString(CultureInfo.CurrentCulture),
				".",
				(ip & 255L).ToString(CultureInfo.CurrentCulture)
			});
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000A1D8 File Offset: 0x000083D8
		public static string DecodeLockIP(string lockIP)
		{
			StringBuilder builder = new StringBuilder(256);
			if (!string.IsNullOrEmpty(lockIP))
			{
				try
				{
					string[] strArray = lockIP.Split(new string[]
					{
						"$$$"
					}, StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < strArray.Length; i++)
					{
						string[] strArray2 = strArray[i].Split(new string[]
						{
							"----"
						}, StringSplitOptions.RemoveEmptyEntries);
						builder.Append(StringHelper.DecodeIP(Convert.ToInt64(strArray2[0], CultureInfo.CurrentCulture)) + "----" + StringHelper.DecodeIP(Convert.ToInt64(strArray2[1], CultureInfo.CurrentCulture)) + "\n");
					}
					return builder.ToString().TrimEnd(new char[]
					{
						'\n'
					});
				}
				catch (IndexOutOfRangeException)
				{
					return builder.ToString();
				}
			}
			return builder.ToString();
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000A2B0 File Offset: 0x000084B0
		public static double EncodeIP(string sip)
		{
			if (string.IsNullOrEmpty(sip))
			{
				return 0.0;
			}
			string[] array = sip.Split(new char[]
			{
				'.'
			});
			long num = 0L;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				byte num2;
				if (!byte.TryParse(array2[i], out num2))
				{
					return 0.0;
				}
				num = (num << 8 | (long)((ulong)num2));
			}
			return (double)num;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000A314 File Offset: 0x00008514
		public static string EncodeLockIP(string iplist)
		{
			StringBuilder builder = new StringBuilder(256);
			if (!string.IsNullOrEmpty(iplist.Trim()))
			{
				string[] strArray = iplist.Split(new char[]
				{
					'\n'
				});
				for (int i = 0; i < strArray.Length; i++)
				{
					if (!string.IsNullOrEmpty(strArray[i]) && strArray[i].Contains("----"))
					{
						string[] strArray2 = strArray[i].Split(new string[]
						{
							"----"
						}, StringSplitOptions.RemoveEmptyEntries);
						if (strArray2.Length < 2)
						{
							throw new ArgumentException("请填写正确网站黑白名单中的IP地址！");
						}
						if (!DataValidator.IsIP(strArray2[0]) || !DataValidator.IsIP(strArray2[1]))
						{
							throw new ArgumentException("请填写正确网站黑白名单中的IP地址！");
						}
						if (i == 0)
						{
							builder.Append(StringHelper.EncodeIP(strArray2[0]).ToString() + "----" + StringHelper.EncodeIP(strArray2[1]).ToString());
						}
						else
						{
							builder.Append(string.Concat(new object[]
							{
								"$$$",
								StringHelper.EncodeIP(strArray2[0]),
								"----",
								StringHelper.EncodeIP(strArray2[1])
							}));
						}
					}
				}
			}
			return builder.ToString();
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000A44C File Offset: 0x0000864C
		public static string FilterInvalidChar(string str, FilterOptions options)
		{
			if (string.IsNullOrEmpty(str))
			{
				return string.Empty;
			}
			StringBuilder builder = new StringBuilder(str.Length);
			for (int i = 0; i < str.Length; i++)
			{
				int num2 = (int)str[i];
				if (num2 >= 48 && num2 <= 57 && (FilterOptions.HoldNumber & options) == FilterOptions.HoldNumber)
				{
					builder.Append(str[i]);
				}
				else if (((num2 >= 65 && num2 <= 90) || (num2 >= 97 && num2 <= 122)) && (FilterOptions.HoldLetter & options) == FilterOptions.HoldLetter)
				{
					builder.Append(str[i]);
				}
				else if (num2 >= 19968 && num2 <= 40869 && (FilterOptions.HoldChinese & options) == FilterOptions.HoldChinese)
				{
					builder.Append(str[i]);
				}
				else if (((num2 >= 65296 && num2 <= 65305) || (num2 >= 65313 && num2 <= 65338) || (num2 >= 65345 && num2 <= 65370)) && (FilterOptions.SBCToDBC & options) == FilterOptions.SBCToDBC)
				{
					builder.Append((char)(num2 - 65248));
				}
			}
			return builder.ToString();
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000A550 File Offset: 0x00008750
		public static string FilterScript(string conStr, string filterItem)
		{
			string str = conStr.Replace("\r", "{$Chr13}").Replace("\n", "{$Chr10}");
			foreach (string str2 in filterItem.Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries))
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(str2);
				if (num <= 1716644298U)
				{
					if (num <= 1248411368U)
					{
						if (num != 370409409U)
						{
							if (num == 1248411368U)
							{
								if (str2 == "Div")
								{
									str = StringHelper.CollectionFilter(str, str2, 3);
								}
							}
						}
						else if (str2 == "Iframe")
						{
							str = StringHelper.CollectionFilter(str, str2, 2);
						}
					}
					else if (num != 1416096886U)
					{
						if (num != 1470231536U)
						{
							if (num == 1716644298U)
							{
								if (str2 == "Script")
								{
									str = StringHelper.CollectionFilter(str, str2, 2);
								}
							}
						}
						else if (str2 == "Html")
						{
							str = StringHelper.StripTags(str);
							if (!string.IsNullOrEmpty(str))
							{
								str = str.Replace("{$Chr13}", string.Empty).Replace("{$Chr10}", string.Empty).Trim();
								break;
							}
							break;
						}
					}
					else if (str2 == "Style")
					{
						str = StringHelper.CollectionFilter(str, str2, 2);
					}
				}
				else if (num <= 3289118412U)
				{
					if (num != 2809814704U)
					{
						if (num != 2879928289U)
						{
							if (num == 3289118412U)
							{
								if (str2 == "A")
								{
									str = StringHelper.CollectionFilter(str, str2, 3);
								}
							}
						}
						else if (str2 == "Span")
						{
							str = StringHelper.CollectionFilter(str, str2, 3);
						}
					}
					else if (str2 == "Font")
					{
						str = StringHelper.CollectionFilter(str, str2, 3);
					}
				}
				else if (num != 3607948159U)
				{
					if (num != 3851314394U)
					{
						if (num == 3882990756U)
						{
							if (str2 == "Img")
							{
								str = StringHelper.CollectionFilter(str, str2, 1);
							}
						}
					}
					else if (str2 == "Object")
					{
						str = StringHelper.CollectionFilter(str, str2, 2);
					}
				}
				else if (str2 == "Table")
				{
					str = StringHelper.CollectionFilter(StringHelper.CollectionFilter(StringHelper.CollectionFilter(StringHelper.CollectionFilter(StringHelper.CollectionFilter(str, str2, 3), "Tbody", 3), "Tr", 3), "Td", 3), "Th", 3);
				}
			}
			return str.Replace("{$Chr13}", "\r").Replace("{$Chr10}", "\n");
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000A848 File Offset: 0x00008A48
		public static bool FoundCharInArr(string checkStr, string findStr)
		{
			return StringHelper.FoundCharInArr(checkStr, findStr, ",");
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000A858 File Offset: 0x00008A58
		public static bool FoundCharInArr(string checkStr, string findStr, string split)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(split))
			{
				split = ",";
			}
			if (!string.IsNullOrEmpty(checkStr))
			{
				if (string.IsNullOrEmpty(checkStr))
				{
					return flag;
				}
				checkStr = split + checkStr + split;
				if (findStr.IndexOf(split, StringComparison.Ordinal) != -1)
				{
					string[] strArray = findStr.Split(new char[]
					{
						Convert.ToChar(split, CultureInfo.CurrentCulture)
					});
					for (int i = 0; i < strArray.Length; i++)
					{
						if (checkStr.Contains(split + strArray[i] + split))
						{
							return true;
						}
					}
					return flag;
				}
				if (checkStr.Contains(split + findStr + split))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000A8F0 File Offset: 0x00008AF0
		private static string GetGbkX(char ch)
		{
			string strA = ch.ToString();
			if (string.Compare(strA, "吖", StringComparison.CurrentCulture) < 0)
			{
				return strA;
			}
			if (string.Compare(strA, "八", StringComparison.CurrentCulture) < 0)
			{
				return "A";
			}
			if (string.Compare(strA, "嚓", StringComparison.CurrentCulture) < 0)
			{
				return "B";
			}
			if (string.Compare(strA, "咑", StringComparison.CurrentCulture) < 0)
			{
				return "C";
			}
			if (string.Compare(strA, "妸", StringComparison.CurrentCulture) < 0)
			{
				return "D";
			}
			if (string.Compare(strA, "发", StringComparison.CurrentCulture) < 0)
			{
				return "E";
			}
			if (string.Compare(strA, "旮", StringComparison.CurrentCulture) < 0)
			{
				return "F";
			}
			if (string.Compare(strA, "铪", StringComparison.CurrentCulture) < 0)
			{
				return "G";
			}
			if (string.Compare(strA, "讥", StringComparison.CurrentCulture) < 0)
			{
				return "H";
			}
			if (string.Compare(strA, "咔", StringComparison.CurrentCulture) < 0)
			{
				return "J";
			}
			if (string.Compare(strA, "垃", StringComparison.CurrentCulture) < 0)
			{
				return "K";
			}
			if (string.Compare(strA, "嘸", StringComparison.CurrentCulture) < 0)
			{
				return "L";
			}
			if (string.Compare(strA, "拏", StringComparison.CurrentCulture) < 0)
			{
				return "M";
			}
			if (string.Compare(strA, "噢", StringComparison.CurrentCulture) < 0)
			{
				return "N";
			}
			if (string.Compare(strA, "妑", StringComparison.CurrentCulture) < 0)
			{
				return "O";
			}
			if (string.Compare(strA, "七", StringComparison.CurrentCulture) < 0)
			{
				return "P";
			}
			if (string.Compare(strA, "亽", StringComparison.CurrentCulture) < 0)
			{
				return "Q";
			}
			if (string.Compare(strA, "仨", StringComparison.CurrentCulture) < 0)
			{
				return "R";
			}
			if (string.Compare(strA, "他", StringComparison.CurrentCulture) < 0)
			{
				return "S";
			}
			if (string.Compare(strA, "哇", StringComparison.CurrentCulture) < 0)
			{
				return "T";
			}
			if (string.Compare(strA, "夕", StringComparison.CurrentCulture) < 0)
			{
				return "W";
			}
			if (string.Compare(strA, "丫", StringComparison.CurrentCulture) < 0)
			{
				return "X";
			}
			if (string.Compare(strA, "帀", StringComparison.CurrentCulture) < 0)
			{
				return "Y";
			}
			if (string.Compare(strA, "咗", StringComparison.CurrentCulture) < 0)
			{
				return "Z";
			}
			return strA.ToString();
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000AB00 File Offset: 0x00008D00
		public static decimal GetHashKey(string input, FilterOptions options)
		{
			if (string.IsNullOrEmpty(input))
			{
				return 0m;
			}
			input = StringHelper.FilterInvalidChar(input, options);
			char[] chArray = StringHelper.MD5(input).Substring(8, 16).ToCharArray();
			byte[] buffer = new byte[chArray.Length];
			StringBuilder builder = new StringBuilder();
			for (int i = 0; i < chArray.Length; i++)
			{
				buffer[i] = Convert.ToByte(chArray[i].ToString(), 16);
				builder.Append(buffer[i].ToString());
			}
			return DataConverter.CDecimal(builder);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000AB84 File Offset: 0x00008D84
		public static string GetInitial(string str)
		{
			str = StringHelper.FilterInvalidChar(str, (FilterOptions)15);
			StringBuilder builder = new StringBuilder();
			for (int i = 0; i < str.Length; i++)
			{
				if (str[i] < '{')
				{
					builder.Append(str[i]);
				}
				else
				{
					builder.Append(StringHelper.GetGbkX(str[i]));
				}
			}
			return builder.ToString();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000ABE8 File Offset: 0x00008DE8
		public static double GetStringHashKey(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return 0.0;
			}
			input = StringHelper.FilterInvalidChar(input, (FilterOptions)14);
			string s = StringHelper.MD5(input).Substring(8, 16);
			return BitConverter.ToDouble(Encoding.UTF8.GetBytes(s), 0);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000AC31 File Offset: 0x00008E31
		public static bool IsIncludeChinese(string inputData)
		{
			return new Regex("[一-龥]").Match(inputData).Success;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000AC48 File Offset: 0x00008E48
		public static string MD5(string input)
		{
			string result;
			using (MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider())
			{
				result = BitConverter.ToString(provider.ComputeHash(Encoding.UTF8.GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000ACA8 File Offset: 0x00008EA8
		public static int MD5D(string strText)
		{
			int i;
			using (MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider())
			{
				byte[] bytes = Encoding.Default.GetBytes(strText);
				bytes = provider.ComputeHash(bytes);
				StringBuilder builder = new StringBuilder();
				foreach (byte num in bytes)
				{
					builder.Append(num.ToString("D", CultureInfo.CurrentCulture).ToLower(CultureInfo.CurrentCulture));
				}
				string input = builder.ToString();
				if (input.Length >= 9)
				{
					input = "9" + input.Substring(1, 8);
				}
				else
				{
					input = "9" + input;
				}
				provider.Clear();
				i = DataConverter.CLng(input);
			}
			return i;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000AD74 File Offset: 0x00008F74
		public static string MD5GB2312(string input)
		{
			string result;
			using (MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider())
			{
				result = BitConverter.ToString(provider.ComputeHash(Encoding.GetEncoding("gb2312").GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000ADDC File Offset: 0x00008FDC
		public static string RemoveXss(string input)
		{
			string str;
			do
			{
				str = input;
				input = Regex.Replace(input, "(&#*\\w+)[\\x00-\\x20]+;", "$1;");
				input = Regex.Replace(input, "(&#x*[0-9A-F]+);*", "$1;", RegexOptions.IgnoreCase);
				input = Regex.Replace(input, "&(amp|lt|gt|nbsp|quot);", "&amp;$1;");
				input = HttpUtility.HtmlDecode(input);
			}
			while (str != input);
			input = Regex.Replace(input, "(?<=(<[\\s\\S]*=\\s*\"[^\"]*))>(?=([^\"]*\"[\\s\\S]*>))", "&gt;", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(?<=(<[\\s\\S]*=\\s*'[^']*))>(?=([^']*'[\\s\\S]*>))", "&gt;", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(?<=(<[\\s\\S]*=\\s*`[^`]*))>(?=([^`]*`[\\s\\S]*>))", "&gt;", RegexOptions.IgnoreCase);
			do
			{
				str = input;
				input = Regex.Replace(input, "(<[^>]+?style[\\x00-\\x20]*=[\\x00-\\x20]*[^>]*?)\\\\([^>]*>)", "$1/$2", RegexOptions.IgnoreCase);
			}
			while (str != input);
			input = Regex.Replace(input, "[\\x00-\\x08\\x0b-\\x0c\\x0e-\\x19]", string.Empty);
			input = Regex.Replace(input, "(<[^>]+?[\\x00-\\x20\"'/])(on|xmlns)[^>]*>", "$1>", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "([a-z]*)[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*)[\\x00-\\x20]*j[\\x00-\\x20]*a[\\x00-\\x20]*v[\\x00-\\x20]*a[\\x00-\\x20]*s[\\x00-\\x20]*c[\\x00-\\x20]*r[\\x00-\\x20]*i[\\x00-\\x20]*p[\\x00-\\x20]*t[\\x00-\\x20]*:", "$1=$2nojavascript...", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "([a-z]*)[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*)[\\x00-\\x20]*v[\\x00-\\x20]*b[\\x00-\\x20]*s[\\x00-\\x20]*c[\\x00-\\x20]*r[\\x00-\\x20]*i[\\x00-\\x20]*p[\\x00-\\x20]*t[\\x00-\\x20]*:", "$1=$2novbscript...", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(<[^>]+style[\\x00-\\x20]*=[\\x00-\\x20]*[^>]*?)/\\*[^>]*\\*/([^>]*>)", "$1$2", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(<[^>]+?)style[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*).*?[eｅＥ][xｘＸ][pｐＰ][rｒＲ][eｅＥ][sｓＳ][sｓＳ][iｉＩ][oｏＯ][nｎＮ][\\x00-\\x20]*[\\(\\（][^>]*>", "$1>", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(<[^>]+?)style[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*).*?behaviour[^>]*>", "$1>", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(<[^>]+?)style[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*).*?behavior[^>]*>", "$1>", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(<[^>]+?)style[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*).*?s[\\x00-\\x20]*c[\\x00-\\x20]*r[\\x00-\\x20]*i[\\x00-\\x20]*p[\\x00-\\x20]*t[\\x00-\\x20]*:*[^>]*>", "$1>", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "</*\\w+:\\w[^>]*>", "\u3000");
			string str2;
			do
			{
				str2 = input;
				input = Regex.Replace(input, "</*(applet|meta|xml|blink|link|style|script|embed|object|iframe|frame|frameset|ilayer|layer|bgsound|title|base)[^>]*>?", "\u3000", RegexOptions.IgnoreCase);
			}
			while (str2 != input);
			return input;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000AF68 File Offset: 0x00009168
		public static string ReplaceChar(string source, char replace, char newchar)
		{
			StringBuilder builder = new StringBuilder();
			if (string.IsNullOrEmpty(source))
			{
				return builder.ToString();
			}
			source = source.Trim();
			if (source.Contains(replace.ToString()))
			{
				for (int i = 0; i < source.Length; i++)
				{
					if (source[i] == replace)
					{
						if (i < source.Length - 1 && source[i] != source[i + 1])
						{
							builder.Append(newchar);
						}
					}
					else
					{
						builder.Append(source[i]);
					}
				}
			}
			else
			{
				builder.Append(source);
			}
			return builder.ToString().Trim();
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000B008 File Offset: 0x00009208
		public static string Sha1(string input)
		{
			string result;
			using (SHA1CryptoServiceProvider provider = new SHA1CryptoServiceProvider())
			{
				result = BitConverter.ToString(provider.ComputeHash(Encoding.UTF8.GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000B068 File Offset: 0x00009268
		public static string StripTags(string input)
		{
			return new Regex("<([^<]|\n)+?>").Replace(input, string.Empty);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000B080 File Offset: 0x00009280
		public static string SubString(string demand, int length, string substitute)
		{
			demand = DataSecurity.HtmlDecode(demand);
			if (Encoding.Default.GetBytes(demand).Length <= length)
			{
				return demand;
			}
			Encoding encoding = new ASCIIEncoding();
			length -= Encoding.Default.GetBytes(substitute).Length;
			int num = 0;
			StringBuilder builder = new StringBuilder();
			byte[] bytes = encoding.GetBytes(demand);
			for (int i = 0; i < bytes.Length; i++)
			{
				if (bytes[i] == 63)
				{
					num += 2;
				}
				else
				{
					num++;
				}
				if (num > length)
				{
					break;
				}
				builder.Append(demand.Substring(i, 1));
			}
			builder.Append(substitute);
			return builder.ToString();
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000B10C File Offset: 0x0000930C
		public static int SubStringLength(string demand)
		{
			if (string.IsNullOrEmpty(demand))
			{
				return 0;
			}
			Encoding encoding = new ASCIIEncoding();
			int num = 0;
			byte[] bytes = encoding.GetBytes(demand);
			for (int i = 0; i < bytes.Length; i++)
			{
				if (bytes[i] == 63)
				{
					num += 2;
				}
				else
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000B151 File Offset: 0x00009351
		public static string Trim(string returnStr)
		{
			if (!string.IsNullOrEmpty(returnStr))
			{
				return returnStr.Trim();
			}
			return string.Empty;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000B167 File Offset: 0x00009367
		public static bool ValidateMD5(string password, string encryptedValue)
		{
			return string.Compare(password, encryptedValue, StringComparison.Ordinal) == 0 || string.Compare(password, encryptedValue.Substring(8, 16), StringComparison.Ordinal) == 0;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000B188 File Offset: 0x00009388
		public static string SubString(string toSub, int startIndex, int length)
		{
			byte[] subbyte = Encoding.Default.GetBytes(toSub);
			string Sub = toSub;
			if (length > 0 && subbyte.Length > length)
			{
				Sub = Encoding.Default.GetString(subbyte, startIndex, length);
			}
			return Sub;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000B1BC File Offset: 0x000093BC
		public static string CutString(string inputString, int len)
		{
			if (string.IsNullOrEmpty(inputString))
			{
				return "";
			}
			Encoding encoding = new ASCIIEncoding();
			int tempLen = 0;
			string tempString = "";
			byte[] s = encoding.GetBytes(inputString);
			for (int i = 0; i < s.Length; i++)
			{
				if (s[i] == 63)
				{
					tempLen += 2;
				}
				else
				{
					tempLen++;
				}
				try
				{
					tempString += inputString.Substring(i, 1);
				}
				catch
				{
					break;
				}
				if (tempLen > len)
				{
					break;
				}
			}
			if (Encoding.Default.GetBytes(inputString).Length > len)
			{
				tempString += "…";
			}
			return tempString;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000B250 File Offset: 0x00009450
		public static string DropHTML(string Htmlstring)
		{
			if (string.IsNullOrEmpty(Htmlstring))
			{
				return "";
			}
			Htmlstring = Regex.Replace(Htmlstring, "<script[^>]*?>.*?</script>", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "<(.[^>]*)>", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "([\\r\\n])[\\s]+", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "-->", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "<!--.*", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(quot|#34);", "\"", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(amp|#38);", "&", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(lt|#60);", "<", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(gt|#62);", ">", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(nbsp|#160);", " ", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(iexcl|#161);", "¡", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(cent|#162);", "¢", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(pound|#163);", "£", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(copy|#169);", "©", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&#(\\d+);", "", RegexOptions.IgnoreCase);
			Htmlstring.Replace("<", "");
			Htmlstring.Replace(">", "");
			Htmlstring.Replace("\r\n", "");
			Htmlstring = HttpUtility.HtmlEncode(Htmlstring).Trim();
			return Htmlstring;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000B3C9 File Offset: 0x000095C9
		public static string DropHTML(string Htmlstring, int strLen)
		{
			return StringHelper.CutString(StringHelper.DropHTML(Htmlstring), strLen);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000B3D8 File Offset: 0x000095D8
		public static string ToText(string htmlString)
		{
			htmlString = Regex.Replace(htmlString, "<", "&lt;", RegexOptions.IgnoreCase);
			htmlString = Regex.Replace(htmlString, ">", "&gt;", RegexOptions.IgnoreCase);
			htmlString = Regex.Replace(htmlString, "\\\\", "&quot;", RegexOptions.IgnoreCase);
			htmlString = Regex.Replace(htmlString, "'", "&#39;", RegexOptions.IgnoreCase);
			return htmlString;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000B434 File Offset: 0x00009634
		public static string ToHtml(string str)
		{
			str = Regex.Replace(str, "&lt;", "<", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&gt;", ">", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&quot;", "\\\\", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&#39;", "'", RegexOptions.IgnoreCase);
			return str;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000B490 File Offset: 0x00009690
		public static string FilterIllegalWords(string str)
		{
			string[] words = ConfigHelper.GetConfigString("FilterWord").Split(new char[]
			{
				'|'
			});
			if (words.Length != 0)
			{
				foreach (string item in words)
				{
					str = str.Replace(item, "".PadLeft(item.Length, '*'));
				}
			}
			return str;
		}
	}
}
