using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace YuYue.Common
{
	// Token: 0x0200000A RID: 10
	public class DataSecurity
	{
		// Token: 0x0600004B RID: 75 RVA: 0x000027CC File Offset: 0x000009CC
		protected DataSecurity()
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000027D4 File Offset: 0x000009D4
		public static string ConvertToJavaScript(string str)
		{
			str = str.Replace("\\", "\\\\");
			str = str.Replace("\n", "\\n");
			str = str.Replace("\r", "\\r");
			str = str.Replace("\"", "\\\"");
			str = str.Replace("'", "\\'");
			return str;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000283C File Offset: 0x00000A3C
		public static bool IsGuid(string strToValidate)
		{
			bool isGuid = false;
			string strRegexPatten = "^(\\{){0,1}[0-9a-fA-F]{8}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{12}(\\}){0,1}$";
			if (strToValidate != null && !strToValidate.Equals(""))
			{
				isGuid = Regex.IsMatch(strToValidate, strRegexPatten);
			}
			return isGuid;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000286C File Offset: 0x00000A6C
		public static string FilterBadChar(string strchar, string strchars)
		{
			string input = string.Empty;
			if (string.IsNullOrEmpty(strchar))
			{
				return string.Empty;
			}
			string[] strArray = strchars.Split(new char[]
			{
				'§'
			});
			StringBuilder builder = new StringBuilder(strchar);
			for (int i = 0; i < strArray.Length; i++)
			{
				input = builder.Replace(strArray[i], string.Empty).ToString();
			}
			return input;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000028D4 File Offset: 0x00000AD4
		public static string FilterBadChar(string strchar)
		{
			string input = string.Empty;
			if (string.IsNullOrEmpty(strchar))
			{
				return string.Empty;
			}
			string[] strArray = new string[]
			{
				"+",
				"'",
				"%",
				"^",
				"&",
				"?",
				"(",
				")",
				"<",
				">",
				"[",
				"]",
				"{",
				"}",
				"/",
				"\"",
				";",
				":",
				"Chr(34)",
				"Chr(0)",
				"--"
			};
			StringBuilder builder = new StringBuilder(strchar);
			for (int i = 0; i < strArray.Length; i++)
			{
				input = builder.Replace(strArray[i], string.Empty).ToString();
			}
			return Regex.Replace(input, "@+", "@");
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000029F4 File Offset: 0x00000BF4
		public static string FilteSQLStrAll(string strchar)
		{
			if (strchar != null && strchar != "")
			{
				strchar = strchar.Replace("\r\n", "");
				strchar = strchar.Replace("'", "''");
				strchar = strchar.Replace("(", "（");
				strchar = strchar.Replace(")", "）");
				strchar = Regex.Replace(strchar, "<script[^>]*?>.*?</script>", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "select ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "insert ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "delete from ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "count''", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "drop table ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "truncate ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, " asc", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "mid ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "char ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "xp_cmdshell ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "exec master ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "net localgroup administrators", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, " and ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "net user ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, " or ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, " net ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "--", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "delete ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "drop ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "script ", "", RegexOptions.IgnoreCase);
			}
			return strchar;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002BF0 File Offset: 0x00000DF0
		public static string FilteSQLStr(string strchar)
		{
			if (strchar != null && strchar != "")
			{
				strchar = Regex.Replace(strchar, "insert ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "delete from ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "drop table ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "truncate ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "mid ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "xp_cmdshell ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "exec master ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "net localgroup administrators", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "net user", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "net ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "--", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "delete ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "drop ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "script ", "", RegexOptions.IgnoreCase);
			}
			return strchar;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002D20 File Offset: 0x00000F20
		public static string FilterSqlKeyword(string strchar)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(strchar))
			{
				return string.Empty;
			}
			strchar = strchar.ToUpperInvariant();
			string[] strArray = new string[]
			{
				"UPDATE",
				"INSERT",
				"DELETE",
				"DECLARE",
				"@",
				"EXEC",
				"DBCC",
				"ALTER",
				"DROP",
				"CREATE",
				"BACKUP",
				"IF",
				"ELSE",
				"END",
				"ADD",
				"SET",
				"OPEN",
				"CLOSE",
				"BEGIN",
				"RETUN",
				"EXISTS",
				"KILL"
			};
			for (int i = 0; i < strArray.Length; i++)
			{
				if (strchar.Contains(strArray[i] + " ") || strchar.Contains(" " + strArray[i] + " ") || strchar.Contains(" " + strArray[i]))
				{
					strchar = strchar.Replace(strArray[i], string.Empty);
					flag = true;
				}
			}
			if (flag)
			{
				return DataSecurity.FilterSqlKeyword(strchar);
			}
			return strchar;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002E79 File Offset: 0x00001079
		public static string GetArrayValue(int index, string[] field)
		{
			if (field != null && index >= 0 && index < field.Length)
			{
				return field[index];
			}
			return string.Empty;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002E91 File Offset: 0x00001091
		public static string GetArrayValue(int index, Collection<string> field)
		{
			if (index >= 0 && index < field.Count)
			{
				return field[index];
			}
			return string.Empty;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002EAD File Offset: 0x000010AD
		public static string HtmlDecode(object value)
		{
			if (value == null)
			{
				return null;
			}
			return DataSecurity.HtmlDecode(value.ToString());
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002EC0 File Offset: 0x000010C0
		public static string HtmlDecode(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				value = value.Replace("<br>", "\n");
				value = value.Replace("<br/>", "\n");
				value = value.Replace("<br />", "\n");
				value = value.Replace("&gt;", ">");
				value = value.Replace("&lt;", "<");
				value = value.Replace("&nbsp;", " ");
				value = value.Replace("&#39;", "'");
				value = value.Replace("&quot;", "\"");
			}
			return value;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002F69 File Offset: 0x00001169
		public static string HtmlEncode(object value)
		{
			if (value == null)
			{
				return null;
			}
			return DataSecurity.HtmlEncode(value.ToString());
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002F7C File Offset: 0x0000117C
		public static string HtmlEncode(string str)
		{
			if (!string.IsNullOrEmpty(str))
			{
				str = str.Replace("<", "&lt;");
				str = str.Replace(">", "&gt;");
				str = str.Replace(" ", "&nbsp;");
				str = str.Replace("'", "&#39;");
				str = str.Replace("\"", "&quot;");
				str = str.Replace("\r\n", "<br />");
				str = str.Replace("\n", "<br />");
			}
			return str;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003010 File Offset: 0x00001210
		public static string MakeFileRndName()
		{
			return DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.CurrentCulture) + DataSecurity.MakeRandomString("0123456789", 4);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003044 File Offset: 0x00001244
		public static string MakeFolderName()
		{
			return DateTime.Now.ToString("yyyyMM", CultureInfo.CurrentCulture);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003068 File Offset: 0x00001268
		public static string MakeRandomString(int pwdlen)
		{
			return DataSecurity.MakeRandomString("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_*", pwdlen);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003078 File Offset: 0x00001278
		public static string MakeRandomString(string pwdchars, int pwdlen)
		{
			StringBuilder builder = new StringBuilder();
			Random random = new Random();
			for (int i = 0; i < pwdlen; i++)
			{
				int num = random.Next(pwdchars.Length);
				builder.Append(pwdchars[num]);
			}
			return builder.ToString();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000030BE File Offset: 0x000012BE
		public static string PELabelDecode(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				value = value.Replace("ζ#123;", "{");
				value = value.Replace("ζ#125;", "}");
			}
			return value;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000030F0 File Offset: 0x000012F0
		public static string PELabelEncode(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				value = value.Replace("{", "ζ#123;");
				value = value.Replace("}", "ζ#125;");
				value = value.Replace("ζ#123;PE.SiteConfig.uploaddir/ζ#125;", "{PE.SiteConfig.uploaddir/}");
				value = value.Replace("ζ#123;PE.SiteConfig.ApplicationPath/ζ#125;", "{PE.SiteConfig.ApplicationPath/}");
			}
			return value;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003150 File Offset: 0x00001350
		public static string RandomNum(int intlong)
		{
			Random random = new Random();
			StringBuilder builder = new StringBuilder(string.Empty);
			for (int i = 0; i < intlong; i++)
			{
				builder.Append(random.Next(10));
			}
			return builder.ToString();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000318F File Offset: 0x0000138F
		public static string UrlEncode(object value)
		{
			if (value == null)
			{
				return null;
			}
			return DataSecurity.UrlEncode(value.ToString());
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000031A1 File Offset: 0x000013A1
		public static string UrlEncode(string weburl)
		{
			if (string.IsNullOrEmpty(weburl))
			{
				return null;
			}
			return Regex.Replace(weburl, "[^a-zA-Z0-9,-_\\.]+", new MatchEvaluator(DataSecurity.UrlEncodeMatch));
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000031C4 File Offset: 0x000013C4
		public static string UrlEncode(string weburl, bool systemEncode)
		{
			if (string.IsNullOrEmpty(weburl))
			{
				return null;
			}
			if (systemEncode)
			{
				return HttpUtility.UrlEncode(weburl);
			}
			return DataSecurity.UrlEncode(weburl);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000031E0 File Offset: 0x000013E0
		private static string UrlEncodeMatch(Match match)
		{
			string str = match.ToString();
			if (str.Length < 1)
			{
				return str;
			}
			StringBuilder builder = new StringBuilder();
			foreach (char ch in str)
			{
				if (ch > '\u007f')
				{
					builder.AppendFormat("%u{0:X4}", (int)ch);
				}
				else
				{
					builder.AppendFormat("%{0:X2}", (int)ch);
				}
			}
			return builder.ToString();
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003258 File Offset: 0x00001458
		public static string XmlEncode(string str)
		{
			if (!string.IsNullOrEmpty(str))
			{
				str = str.Replace("&", "&amp;");
				str = str.Replace("<", "&lt;");
				str = str.Replace(">", "&gt;");
				str = str.Replace("'", "&apos;");
				str = str.Replace("\"", "&quot;");
			}
			return str;
		}
	}
}
