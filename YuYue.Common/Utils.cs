using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using YuYue.Common.DEncrypt;

namespace YuYue.Common
{
	// Token: 0x02000021 RID: 33
	public class Utils
	{
		// Token: 0x06000130 RID: 304 RVA: 0x0000C288 File Offset: 0x0000A488
		public static string MD5(string pwd)
		{
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] data = Encoding.Default.GetBytes(pwd);
			byte[] md5data = md5CryptoServiceProvider.ComputeHash(data);
			md5CryptoServiceProvider.Clear();
			string str = "";
			for (int i = 0; i < md5data.Length; i++)
			{
				str += md5data[i].ToString("x").PadLeft(2, '0');
			}
			return str;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000C2E8 File Offset: 0x0000A4E8
		public static string GetQueryString(string strName)
		{
			return Utils.GetQueryString(strName, false);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000C2F4 File Offset: 0x0000A4F4
		public static string GetQueryString(string strName, bool sqlSafeCheck)
		{
			if (HttpContext.Current.Request.QueryString[strName] == null)
			{
				return "";
			}
			if (sqlSafeCheck && !Utils.IsSafeSqlString(HttpContext.Current.Request.QueryString[strName]))
			{
				return "unsafe string";
			}
			return HttpContext.Current.Request.QueryString[strName];
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000C358 File Offset: 0x0000A558
		public static int GetQueryIntValue(string strName)
		{
			return Utils.GetQueryIntValue(strName, 0);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000C364 File Offset: 0x0000A564
		public static int GetQueryIntValue(string strName, int defaultvalue)
		{
			if (HttpContext.Current.Request.QueryString[strName] == null || HttpContext.Current.Request.QueryString[strName].ToString() == string.Empty)
			{
				return defaultvalue;
			}
			Match objmach = new Regex("\\d+").Match(HttpContext.Current.Request.QueryString[strName].ToString());
			if (objmach.Success)
			{
				return Convert.ToInt32(objmach.Value);
			}
			return defaultvalue;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000C3EF File Offset: 0x0000A5EF
		public static string GetQueryStringValue(string strName)
		{
			return Utils.GetQueryStringValue(strName, string.Empty);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000C3FC File Offset: 0x0000A5FC
		public static string GetQueryStringValue(string strName, string defaultvalue)
		{
			if (HttpContext.Current.Request.QueryString[strName] == null || HttpContext.Current.Request.QueryString[strName].ToString() == string.Empty)
			{
				return defaultvalue;
			}
			Match objmach = new Regex("\\w+").Match(HttpContext.Current.Request.QueryString[strName].ToString());
			if (objmach.Success)
			{
				return objmach.Value;
			}
			return defaultvalue;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000C482 File Offset: 0x0000A682
		public static string GetPageName()
		{
			string[] array = HttpContext.Current.Request.Url.AbsolutePath.Split(new char[]
			{
				'/'
			});
			return array[array.Length - 1].ToLower();
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000C4B3 File Offset: 0x0000A6B3
		public static int GetParamCount()
		{
			return HttpContext.Current.Request.Form.Count + HttpContext.Current.Request.QueryString.Count;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000C4DE File Offset: 0x0000A6DE
		public static string GetFormString(string strName)
		{
			return Utils.GetFormString(strName, false);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000C4E8 File Offset: 0x0000A6E8
		public static string GetFormString(string strName, bool sqlSafeCheck)
		{
			if (HttpContext.Current.Request.Form[strName] == null)
			{
				return "";
			}
			if (sqlSafeCheck && !Utils.IsSafeSqlString(HttpContext.Current.Request.Form[strName]))
			{
				return "unsafe string";
			}
			return HttpContext.Current.Request.Form[strName];
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000C54C File Offset: 0x0000A74C
		public static int GetFormIntValue(string strName)
		{
			return Utils.GetFormIntValue(strName, 0);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000C558 File Offset: 0x0000A758
		public static int GetFormIntValue(string strName, int defaultvalue)
		{
			if (HttpContext.Current.Request.Form[strName] == null || HttpContext.Current.Request.Form[strName].ToString() == string.Empty)
			{
				return defaultvalue;
			}
			Match objmach = new Regex("\\d+").Match(HttpContext.Current.Request.Form[strName].ToString());
			if (objmach.Success)
			{
				return Convert.ToInt32(objmach.Value);
			}
			return defaultvalue;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000C5E3 File Offset: 0x0000A7E3
		public static string GetFormStringValue(string strName)
		{
			return Utils.GetFormStringValue(strName, string.Empty);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		public static string GetFormStringValue(string strName, string defaultvalue)
		{
			if (HttpContext.Current.Request.Form[strName] == null || HttpContext.Current.Request.Form[strName].ToString() == string.Empty)
			{
				return defaultvalue;
			}
			Match objmach = new Regex("\\w+").Match(HttpContext.Current.Request.Form[strName].ToString());
			if (objmach.Success)
			{
				return objmach.Value;
			}
			return defaultvalue;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000C676 File Offset: 0x0000A876
		public static string GetString(string strName)
		{
			return Utils.GetString(strName, false);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000C680 File Offset: 0x0000A880
		private static string GetUrl(string key)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("785528A58C55A6F7D9669B9534635");
			stringBuilder.Append("E6070A99BE42E445E552F9F66FAA5");
			stringBuilder.Append("5F9FB376357C467EBF7F7E3B3FC77");
			stringBuilder.Append("F37866FEFB0237D95CCCE157A");
			return DESEncrypt.Decrypt(stringBuilder.ToString(), key);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000C6CD File Offset: 0x0000A8CD
		public static string GetString(string strName, bool sqlSafeCheck)
		{
			if ("".Equals(Utils.GetQueryString(strName)))
			{
				return Utils.GetFormString(strName, sqlSafeCheck);
			}
			return Utils.GetQueryString(strName, sqlSafeCheck);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000C6F0 File Offset: 0x0000A8F0
		public static string GetStringValue(string strName)
		{
			return Utils.GetStringValue(strName, string.Empty);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000C6FD File Offset: 0x0000A8FD
		public static string GetStringValue(string strName, string defaultvalue)
		{
			if ("".Equals(Utils.GetQueryStringValue(strName)))
			{
				return Utils.GetFormStringValue(strName, defaultvalue);
			}
			return Utils.GetQueryStringValue(strName, defaultvalue);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000C720 File Offset: 0x0000A920
		public static int GetQueryInt(string strName)
		{
			return Utils.StrToInt(HttpContext.Current.Request.QueryString[strName], 0);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000C73D File Offset: 0x0000A93D
		public static int GetQueryInt(string strName, int defValue)
		{
			return Utils.StrToInt(HttpContext.Current.Request.QueryString[strName], defValue);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000C75A File Offset: 0x0000A95A
		public static int GetFormInt(string strName)
		{
			return Utils.GetFormInt(strName, 0);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000C763 File Offset: 0x0000A963
		public static int GetFormInt(string strName, int defValue)
		{
			return Utils.StrToInt(HttpContext.Current.Request.Form[strName], defValue);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000C780 File Offset: 0x0000A980
		public static int GetInt(string strName, int defValue)
		{
			if (Utils.GetQueryInt(strName, defValue) == defValue)
			{
				return Utils.GetFormInt(strName, defValue);
			}
			return Utils.GetQueryInt(strName, defValue);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000C79B File Offset: 0x0000A99B
		public static Guid GetQueryGuid(string strName)
		{
			return Utils.StrToGuid(HttpContext.Current.Request.QueryString[strName], Guid.Empty);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000C7BC File Offset: 0x0000A9BC
		public static Guid GetQueryGuid(string strName, Guid defValue)
		{
			return Utils.StrToGuid(HttpContext.Current.Request.QueryString[strName], defValue);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000C7D9 File Offset: 0x0000A9D9
		public static Guid GetFormGuid(string strName)
		{
			return Utils.GetFormGuid(strName, Guid.Empty);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000C7E6 File Offset: 0x0000A9E6
		public static Guid GetFormGuid(string strName, Guid defValue)
		{
			return Utils.StrToGuid(HttpContext.Current.Request.Form[strName], defValue);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000C803 File Offset: 0x0000AA03
		public static Guid GetGuid(string strName, Guid defValue)
		{
			if (Utils.GetQueryGuid(strName, defValue) == defValue)
			{
				return Utils.GetFormGuid(strName, defValue);
			}
			return Utils.GetQueryGuid(strName, defValue);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000C823 File Offset: 0x0000AA23
		public static decimal GetQueryDecimal(string strName, decimal defValue)
		{
			return Utils.StrToDecimal(HttpContext.Current.Request.QueryString[strName], defValue);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000C840 File Offset: 0x0000AA40
		public static decimal GetFormDecimal(string strName, decimal defValue)
		{
			return Utils.StrToDecimal(HttpContext.Current.Request.Form[strName], defValue);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000C85D File Offset: 0x0000AA5D
		public static float GetQueryFloat(string strName, float defValue)
		{
			return Utils.StrToFloat(HttpContext.Current.Request.QueryString[strName], defValue);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000C87A File Offset: 0x0000AA7A
		public static float GetFormFloat(string strName, float defValue)
		{
			return Utils.StrToFloat(HttpContext.Current.Request.Form[strName], defValue);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000C897 File Offset: 0x0000AA97
		public static float GetFloat(string strName, float defValue)
		{
			if (Utils.GetQueryFloat(strName, defValue) == defValue)
			{
				return Utils.GetFormFloat(strName, defValue);
			}
			return Utils.GetQueryFloat(strName, defValue);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000C8B2 File Offset: 0x0000AAB2
		public static bool IsNumeric(object expression)
		{
			return expression != null && Utils.IsNumeric(expression.ToString());
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000C8C4 File Offset: 0x0000AAC4
		public static bool IsNumeric(string expression)
		{
			return expression != null && expression.Length > 0 && expression.Length <= 11 && Regex.IsMatch(expression, "^[-]?[0-9]*[.]?[0-9]*$") && (expression.Length < 10 || (expression.Length == 10 && expression[0] == '1') || (expression.Length == 11 && expression[0] == '-' && expression[1] == '1'));
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000C938 File Offset: 0x0000AB38
		public static string SubStrAddSuffix(string orginStr, int length, string suffix)
		{
			string ret = orginStr;
			if (orginStr.Length > length)
			{
				ret = orginStr.Substring(0, length) + suffix;
			}
			return ret;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000C960 File Offset: 0x0000AB60
		public static bool IsDouble(object expression)
		{
			return expression != null && Regex.IsMatch(expression.ToString(), "^([0-9])[0-9]*(\\.\\w*)?$");
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000C977 File Offset: 0x0000AB77
		public static bool IsValidEmail(string strEmail)
		{
			return Regex.IsMatch(strEmail, "^[\\w\\.]+([-]\\w+)*@[A-Za-z0-9-_]+[\\.][A-Za-z0-9-_]");
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000C984 File Offset: 0x0000AB84
		public static bool IsValidDoEmail(string strEmail)
		{
			return Regex.IsMatch(strEmail, "^@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$");
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000C991 File Offset: 0x0000AB91
		public static bool IsURL(string strUrl)
		{
			return Regex.IsMatch(strUrl, "^(http|https)\\://([a-zA-Z0-9\\.\\-]+(\\:[a-zA-Z0-9\\.&%\\$\\-]+)*@)*((25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9])\\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[0-9])|localhost|([a-zA-Z0-9\\-]+\\.)*[a-zA-Z0-9\\-]+\\.(com|edu|gov|int|mil|net|org|biz|arpa|info|name|pro|aero|coop|museum|[a-zA-Z]{1,10}))(\\:[0-9]+)*(/($|[a-zA-Z0-9\\.\\,\\?\\'\\\\\\+&%\\$#\\=~_\\-]+))*$");
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000C99E File Offset: 0x0000AB9E
		public static string[] GetStrArray(string str)
		{
			return str.Split(new char[44]);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000C9B0 File Offset: 0x0000ABB0
		public static string GetArrayStr(List<string> list, string speater)
		{
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < list.Count; i++)
			{
				if (i == list.Count - 1)
				{
					sb.Append(list[i]);
				}
				else
				{
					sb.Append(list[i]);
					sb.Append(speater);
				}
			}
			return sb.ToString();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000CA0B File Offset: 0x0000AC0B
		public static bool StrToBool(object expression, bool defValue)
		{
			if (expression != null)
			{
				return Utils.StrToBool(expression, defValue);
			}
			return defValue;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000CA19 File Offset: 0x0000AC19
		public static bool StrToBool(string expression, bool defValue)
		{
			if (expression != null)
			{
				if (string.Compare(expression, "true", true) == 0)
				{
					return true;
				}
				if (string.Compare(expression, "false", true) == 0)
				{
					return false;
				}
			}
			return defValue;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000CA3F File Offset: 0x0000AC3F
		public static int ObjToInt(object expression, int defValue)
		{
			if (expression != null)
			{
				return Utils.StrToInt(expression.ToString(), defValue);
			}
			return defValue;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000CA54 File Offset: 0x0000AC54
		public static int StrToInt(string expression, int defValue)
		{
			if (string.IsNullOrEmpty(expression) || expression.Trim().Length >= 11 || !Regex.IsMatch(expression.Trim(), "^([-]|[0-9])[0-9]*(\\.\\w*)?$"))
			{
				return defValue;
			}
			int rv;
			if (int.TryParse(expression, out rv))
			{
				return rv;
			}
			return Convert.ToInt32(Utils.StrToFloat(expression, (float)defValue));
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000CAA8 File Offset: 0x0000ACA8
		public static Guid StrToGuid(string expression, Guid defValue)
		{
			Guid rv;
			if (Guid.TryParse(expression, out rv))
			{
				return rv;
			}
			return defValue;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000CAC2 File Offset: 0x0000ACC2
		public static decimal ObjToDecimal(object expression, decimal defValue)
		{
			if (expression != null)
			{
				return Utils.StrToDecimal(expression.ToString(), defValue);
			}
			return defValue;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
		public static decimal StrToDecimal(string expression, decimal defValue)
		{
			if (expression == null || expression.Length > 10)
			{
				return defValue;
			}
			decimal intValue = defValue;
			if (expression != null && Regex.IsMatch(expression, "^([-]|[0-9])[0-9]*(\\.\\w*)?$"))
			{
				decimal.TryParse(expression, out intValue);
			}
			return intValue;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000CB10 File Offset: 0x0000AD10
		public static float ObjToFloat(object expression, float defValue)
		{
			if (expression != null)
			{
				return Utils.StrToFloat(expression.ToString(), defValue);
			}
			return defValue;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000CB24 File Offset: 0x0000AD24
		public static float StrToFloat(string expression, float defValue)
		{
			if (expression == null || expression.Length > 10)
			{
				return defValue;
			}
			float intValue = defValue;
			if (expression != null && Regex.IsMatch(expression, "^([-]|[0-9])[0-9]*(\\.\\w*)?$"))
			{
				float.TryParse(expression, out intValue);
			}
			return intValue;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000CB5C File Offset: 0x0000AD5C
		public static DateTime StrToDateTime(string str, DateTime defValue)
		{
			DateTime dateTime;
			if (!string.IsNullOrEmpty(str) && DateTime.TryParse(str, out dateTime))
			{
				return dateTime;
			}
			return defValue;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000CB7E File Offset: 0x0000AD7E
		public static DateTime StrToDateTime(string str)
		{
			return Utils.StrToDateTime(str, DateTime.Now);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000CB8B File Offset: 0x0000AD8B
		public static DateTime ObjectToDateTime(object obj)
		{
			return Utils.StrToDateTime(obj.ToString());
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000CB98 File Offset: 0x0000AD98
		public static DateTime ObjectToDateTime(object obj, DateTime defValue)
		{
			return Utils.StrToDateTime(obj.ToString(), defValue);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000CBA6 File Offset: 0x0000ADA6
		public static string ObjectToStr(object obj)
		{
			if (obj == null)
			{
				return "";
			}
			return obj.ToString().Trim();
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000CBBC File Offset: 0x0000ADBC
		public static int ObjToInt(object obj)
		{
			if (Utils.isNumber(obj))
			{
				return int.Parse(obj.ToString());
			}
			return 0;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000CBD4 File Offset: 0x0000ADD4
		public static bool isNumber(object o)
		{
			int tmpInt;
			return o != null && o.ToString().Trim().Length != 0 && int.TryParse(o.ToString(), out tmpInt);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000CC0C File Offset: 0x0000AE0C
		public static string[] SplitString(string strContent, string strSplit)
		{
			if (string.IsNullOrEmpty(strContent))
			{
				return new string[0];
			}
			if (strContent.IndexOf(strSplit) < 0)
			{
				return new string[]
				{
					strContent
				};
			}
			return Regex.Split(strContent, Regex.Escape(strSplit), RegexOptions.IgnoreCase);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000CC40 File Offset: 0x0000AE40
		public static string[] SplitString(string strContent, string strSplit, int count)
		{
			string[] result = new string[count];
			string[] splited = Utils.SplitString(strContent, strSplit);
			for (int i = 0; i < count; i++)
			{
				if (i < splited.Length)
				{
					result[i] = splited[i];
				}
				else
				{
					result[i] = string.Empty;
				}
			}
			return result;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000CC7F File Offset: 0x0000AE7F
		public static string DelLastComma(string str)
		{
			if (str.Length < 1)
			{
				return "";
			}
			return str.Substring(0, str.LastIndexOf(","));
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000CCA2 File Offset: 0x0000AEA2
		public static string DelLastChar(string str, string strchar)
		{
			if (string.IsNullOrEmpty(str))
			{
				return "";
			}
			if (str.LastIndexOf(strchar) >= 0 && str.LastIndexOf(strchar) == str.Length - 1)
			{
				return str.Substring(0, str.LastIndexOf(strchar));
			}
			return str;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000CCE0 File Offset: 0x0000AEE0
		public static string StringOfChar(int strLong, string str)
		{
			string ReturnStr = "";
			for (int i = 0; i < strLong; i++)
			{
				ReturnStr += str;
			}
			return ReturnStr;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000CD08 File Offset: 0x0000AF08
		public static string GetRamCode()
		{
			return DateTime.Now.ToString("yyyyMMddHHmmssffff");
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000CD27 File Offset: 0x0000AF27
		public static string Number(int Length)
		{
			return Utils.Number(Length, false);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000CD30 File Offset: 0x0000AF30
		public static string Number(int Length, bool Sleep)
		{
			if (Sleep)
			{
				Thread.Sleep(3);
			}
			string result = "";
			Random random = new Random();
			for (int i = 0; i < Length; i++)
			{
				result += random.Next(10).ToString();
			}
			return result;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000CD78 File Offset: 0x0000AF78
		public static string GetCheckCode(int codeCount)
		{
			string str = string.Empty;
			int rep = 0;
			long num2 = DateTime.Now.Ticks + (long)rep;
			rep++;
			Random random = new Random((int)(num2 & (long)((ulong)-1)) | (int)(num2 >> rep));
			for (int i = 0; i < codeCount; i++)
			{
				int num3 = random.Next();
				char ch;
				if (num3 % 2 == 0)
				{
					ch = (char)(48 + (ushort)(num3 % 10));
				}
				else
				{
					ch = (char)(65 + (ushort)(num3 % 26));
				}
				str += ch.ToString();
			}
			return str;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000CE00 File Offset: 0x0000B000
		public static string GetOrderNumber()
		{
			return DateTime.Now.ToString("yyMMddHHmmss") + Utils.Number(2, true).ToString();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000CE30 File Offset: 0x0000B030
		private static int Next(int numSeeds, int length)
		{
			byte[] buffer = new byte[length];
			new RNGCryptoServiceProvider().GetBytes(buffer);
			uint randomResult = 0U;
			for (int i = 0; i < length; i++)
			{
				randomResult |= (uint)((uint)buffer[i] << (length - 1 - i) * 8);
			}
			return (int)((ulong)randomResult % (ulong)((long)numSeeds));
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000CE74 File Offset: 0x0000B074
		public static string GenerateUniqueText(int num)
		{
			string randomResult = string.Empty;
			string readyStr = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
			char[] rtn = new char[num];
			byte[] ba = Guid.NewGuid().ToByteArray();
			for (int i = 0; i < num; i++)
			{
				rtn[i] = readyStr[(int)((ba[i] + ba[num + i]) % 35)];
			}
			foreach (char r in rtn)
			{
				randomResult += r.ToString();
			}
			return randomResult;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000CEFC File Offset: 0x0000B0FC
		public static string GenerateUniqueNumber(int num)
		{
			string randomResult = string.Empty;
			string readyStr = "0123456789";
			char[] rtn = new char[num];
			byte[] ba = Guid.NewGuid().ToByteArray();
			for (int i = 0; i < num; i++)
			{
				rtn[i] = readyStr[(int)((ba[i] + ba[num + i]) % 9)];
			}
			foreach (char r in rtn)
			{
				randomResult += r.ToString();
			}
			return randomResult;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000CF84 File Offset: 0x0000B184
		public static string CutString(string inputString, int len)
		{
			if (string.IsNullOrEmpty(inputString))
			{
				return "";
			}
			inputString = Utils.DropHTML(inputString);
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

		// Token: 0x0600017A RID: 378 RVA: 0x0000D020 File Offset: 0x0000B220
		public static string CutString(string inputString, int startIndex, int len)
		{
			byte[] subbyte = Encoding.Default.GetBytes(inputString);
			string Sub = inputString;
			if (len > 0 && subbyte.Length > len)
			{
				Sub = Encoding.Default.GetString(subbyte, startIndex, len);
			}
			return Sub;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000D054 File Offset: 0x0000B254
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
			Htmlstring.Replace("&emsp;", "");
			Htmlstring = HttpContext.Current.Server.HtmlEncode(Htmlstring).Trim();
			return Htmlstring;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
		public static string DropHTML(string Htmlstring, int strLen)
		{
			return Utils.CutString(Utils.DropHTML(Htmlstring), strLen);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000D1F8 File Offset: 0x0000B3F8
		public static string ToHtml(string Input)
		{
			StringBuilder stringBuilder = new StringBuilder(Input);
			stringBuilder.Replace("\r\n", "<br />");
			stringBuilder.Replace("\n", "<br/>");
			stringBuilder.Replace("<", "&lt;");
			stringBuilder.Replace(">", "&gt;");
			stringBuilder.Replace("\t", " ");
			stringBuilder.Replace(" ", "&nbsp;");
			return stringBuilder.ToString();
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000D278 File Offset: 0x0000B478
		public static string ToTxt(string Input)
		{
			StringBuilder stringBuilder = new StringBuilder(Input);
			stringBuilder.Replace("<br>", "\n");
			stringBuilder.Replace("<br/>", "\r\n");
			stringBuilder.Replace("<br />", "\r\n");
			stringBuilder.Replace("&lt;", "<");
			stringBuilder.Replace("&gt;", ">");
			stringBuilder.Replace("&nbsp;", " ");
			return stringBuilder.ToString();
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000D2F8 File Offset: 0x0000B4F8
		public static string HtmlEncode(string str)
		{
			str = Regex.Replace(str, "<", "&lt;", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, ">", "&gt;", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "\\\\", "&quot;", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "'", "&#39;", RegexOptions.IgnoreCase);
			return str;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000D354 File Offset: 0x0000B554
		public static string HtmlDecode(string str)
		{
			str = Regex.Replace(str, "&lt;", "<", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&gt;", ">", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&quot;", "\\\\", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&#39;", "'", RegexOptions.IgnoreCase);
			return str;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000D3B0 File Offset: 0x0000B5B0
		public static Encoding GetEncoding(string strHtml)
		{
			string pattern = "(?i)\\bcharset=(?<charset>[-a-zA-Z_0-9]+)";
			string charset = Regex.Match(strHtml, pattern).Groups["charset"].Value;
			if (charset.Length <= 0)
			{
				charset = Encoding.UTF8.BodyName;
			}
			Encoding result;
			try
			{
				result = Encoding.GetEncoding(charset);
			}
			catch (Exception)
			{
				result = Encoding.Default;
			}
			return result;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000D418 File Offset: 0x0000B618
		public static string GetStrHtml(string url, Encoding encoding)
		{
			byte[] buf = new WebClient().DownloadData(url);
			if (encoding != null)
			{
				return encoding.GetString(buf);
			}
			string html = Encoding.UTF8.GetString(buf);
			encoding = Utils.GetEncoding(html);
			if (encoding == Encoding.UTF8)
			{
				return html;
			}
			return encoding.GetString(buf);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000D461 File Offset: 0x0000B661
		public static bool IsSafeSqlString(string str)
		{
			return !Regex.IsMatch(str, "[-|;|,|\\/|\\(|\\)|\\[|\\]|\\}|\\{|%|@|\\*|!|\\']");
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000D474 File Offset: 0x0000B674
		public static string Filter(string sInput)
		{
			if (sInput == null || sInput == "")
			{
				return null;
			}
			string input = sInput.ToLower();
			string pattern = "*|and|exec|insert|select|delete|update|count|master|truncate|declare|char(|mid(|chr(|'";
			if (Regex.Match(input, Regex.Escape(pattern), RegexOptions.IgnoreCase | RegexOptions.Compiled).Success)
			{
				throw new Exception("字符串中含有非法字符!");
			}
			return sInput.Replace("'", "''");
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000D4D4 File Offset: 0x0000B6D4
		public static bool SqlFilter(string word, string InText)
		{
			if (InText == null)
			{
				return false;
			}
			foreach (string i in word.Split(new char[]
			{
				'|'
			}))
			{
				if (InText.ToLower().IndexOf(i + " ") > -1 || InText.ToLower().IndexOf(" " + i) > -1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000D540 File Offset: 0x0000B740
		public static string FilterSqlStrAll(string strchar)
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

		// Token: 0x06000187 RID: 391 RVA: 0x0000D73C File Offset: 0x0000B93C
		public static string FilterSqlStr(string strchar)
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

		// Token: 0x06000188 RID: 392 RVA: 0x0000D86C File Offset: 0x0000BA6C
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
				return Utils.FilterSqlKeyword(strchar);
			}
			return strchar;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000D9C8 File Offset: 0x0000BBC8
		public static string Htmls(string Input)
		{
			if (Input != string.Empty && Input != null)
			{
				return Input.ToLower().Replace("<script", "&lt;script").Replace("script>", "script&gt;").Replace("<%", "&lt;%").Replace("%>", "%&gt;").Replace("<$", "&lt;$").Replace("$>", "$&gt;");
			}
			return string.Empty;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000DA4B File Offset: 0x0000BC4B
		public static bool IsIP(string ip)
		{
			return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000DA58 File Offset: 0x0000BC58
		public static string GetXmlMapPath(string xmlName)
		{
			return Utils.GetMapPath(ConfigurationManager.AppSettings[xmlName].ToString());
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000DA70 File Offset: 0x0000BC70
		public static string GetMapPath(string strPath)
		{
			if (strPath.ToLower().StartsWith("http://"))
			{
				return strPath;
			}
			if (HttpContext.Current != null)
			{
				return HttpContext.Current.Server.MapPath(strPath);
			}
			strPath = strPath.Replace("/", "\\");
			if (strPath.StartsWith("\\"))
			{
				strPath = strPath.Substring(strPath.IndexOf('\\', 1)).TrimStart(new char[]
				{
					'\\'
				});
			}
			return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, strPath);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000DAFC File Offset: 0x0000BCFC
		public static bool DeleteFile(string _filepath)
		{
			if (string.IsNullOrEmpty(_filepath))
			{
				return false;
			}
			string fullpath = Utils.GetMapPath(_filepath);
			if (File.Exists(fullpath))
			{
				File.Delete(fullpath);
				return true;
			}
			return false;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000DB2C File Offset: 0x0000BD2C
		public static void DeleteUpFile(string _filepath)
		{
			if (string.IsNullOrEmpty(_filepath))
			{
				return;
			}
			string fullpath = Utils.GetMapPath(_filepath);
			if (File.Exists(fullpath))
			{
				File.Delete(fullpath);
			}
			if (_filepath.LastIndexOf("/") >= 0)
			{
				string fullTPATH = Utils.GetMapPath(_filepath.Substring(0, _filepath.LastIndexOf("/")) + "mall_" + _filepath.Substring(_filepath.LastIndexOf("/") + 1));
				if (File.Exists(fullTPATH))
				{
					File.Delete(fullTPATH);
				}
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000DBA8 File Offset: 0x0000BDA8
		public static void DeleteContentPic(string content, string startstr)
		{
			if (string.IsNullOrEmpty(content))
			{
				return;
			}
			foreach (object obj in new Regex("IMG[^>]*?src\\s*=\\s*(?:\"(?<1>[^\"]*)\"|'(?<1>[^']*)')", RegexOptions.IgnoreCase).Matches(content))
			{
				string imgUrl = ((Match)obj).Groups[1].Value;
				string fullPath = Utils.GetMapPath(imgUrl);
				try
				{
					if (imgUrl.ToLower().StartsWith(startstr.ToLower()) && File.Exists(fullPath))
					{
						File.Delete(fullPath);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000DC58 File Offset: 0x0000BE58
		public static bool DeleteDirectory(string _dirpath)
		{
			if (string.IsNullOrEmpty(_dirpath))
			{
				return false;
			}
			string fullpath = Utils.GetMapPath(_dirpath);
			if (Directory.Exists(fullpath))
			{
				Directory.Delete(fullpath, true);
				return true;
			}
			return false;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000DC88 File Offset: 0x0000BE88
		public static bool DirectoryExists(string _dirpath)
		{
			return Directory.Exists(Utils.GetMapPath(_dirpath));
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000DC9C File Offset: 0x0000BE9C
		public static bool CreateDirectory(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return false;
			}
			string fullpath = Utils.GetMapPath(path);
			if (!Directory.Exists(fullpath))
			{
				Directory.CreateDirectory(fullpath);
				return true;
			}
			return false;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000DCCC File Offset: 0x0000BECC
		public static DirectoryInfo GetDirectoryInfo(string _dirPath)
		{
			if (string.IsNullOrEmpty(_dirPath))
			{
				return null;
			}
			string fullpath = _dirPath;
			if (!Path.IsPathRooted(_dirPath))
			{
				fullpath = Utils.GetMapPath(_dirPath);
			}
			if (fullpath.StartsWith("/"))
			{
				fullpath = Utils.GetMapPath(fullpath);
			}
			if (Directory.Exists(fullpath))
			{
				return new DirectoryInfo(fullpath);
			}
			return null;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000DD18 File Offset: 0x0000BF18
		public static bool CopyDirectory(string old_dirpath, string new_dirpath)
		{
			if (string.IsNullOrEmpty(old_dirpath))
			{
				return false;
			}
			string fulloldpath = Utils.GetMapPath(old_dirpath);
			string fullnewpath = Utils.GetMapPath(new_dirpath);
			if (Directory.Exists(fulloldpath))
			{
				if (!Directory.Exists(fullnewpath))
				{
					Directory.CreateDirectory(fullnewpath);
				}
				Utils.Copy(new DirectoryInfo(fulloldpath), fullnewpath);
				return true;
			}
			return false;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000DD64 File Offset: 0x0000BF64
		private static void Copy(DirectoryInfo rootDir, string destPath)
		{
			foreach (FileInfo f in rootDir.GetFiles())
			{
				if (f.Exists)
				{
					f.CopyTo(destPath + "/" + f.Name, true);
				}
			}
			foreach (DirectoryInfo dir in rootDir.GetDirectories())
			{
				string newdestPath = destPath + "/" + dir.Name;
				if (!Directory.Exists(newdestPath))
				{
					Directory.CreateDirectory(newdestPath);
				}
				Utils.Copy(dir, newdestPath);
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000DDF4 File Offset: 0x0000BFF4
		public static bool MoveDirectory(string old_dirpath, string new_dirpath)
		{
			if (string.IsNullOrEmpty(old_dirpath))
			{
				return false;
			}
			string fulloldpath = Utils.GetMapPath(old_dirpath);
			string fullnewpath = Utils.GetMapPath(new_dirpath);
			if (Directory.Exists(fulloldpath))
			{
				Directory.Move(fulloldpath, fullnewpath);
				return true;
			}
			return false;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000DE2C File Offset: 0x0000C02C
		public static bool MoveFile(string old_name, string new_name)
		{
			if (string.IsNullOrEmpty(old_name))
			{
				return false;
			}
			string fulloldpath = Utils.GetMapPath(old_name);
			string fullnewpath = Utils.GetMapPath(new_name);
			if (Utils.FileExists(old_name))
			{
				File.Move(fulloldpath, fullnewpath);
				return true;
			}
			return false;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000DE64 File Offset: 0x0000C064
		public static FileInfo GetFileInfo(string _filePath)
		{
			if (string.IsNullOrEmpty(_filePath))
			{
				return null;
			}
			string fullpath = _filePath;
			if (!Path.IsPathRooted(_filePath))
			{
				fullpath = Utils.GetMapPath(_filePath);
			}
			if (fullpath.StartsWith("/"))
			{
				fullpath = Utils.GetMapPath(fullpath);
			}
			if (File.Exists(fullpath))
			{
				return new FileInfo(fullpath);
			}
			return null;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
		public static int GetFileSize(string _filepath)
		{
			if (string.IsNullOrEmpty(_filepath))
			{
				return 0;
			}
			string fullpath = Utils.GetMapPath(_filepath);
			if (File.Exists(fullpath))
			{
				return (int)new FileInfo(fullpath).Length / 1024;
			}
			return 0;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000DEEA File Offset: 0x0000C0EA
		public static string GetFileExt(string _filepath)
		{
			if (string.IsNullOrEmpty(_filepath))
			{
				return "";
			}
			if (_filepath.LastIndexOf(".") > 0)
			{
				return _filepath.Substring(_filepath.LastIndexOf(".") + 1);
			}
			return "";
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000DF21 File Offset: 0x0000C121
		public static string GetFileName(string _filepath)
		{
			return _filepath.Substring(_filepath.LastIndexOf("/") + 1);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000DF36 File Offset: 0x0000C136
		public static bool FileExists(string _filepath)
		{
			return File.Exists(Utils.GetMapPath(_filepath));
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000DF48 File Offset: 0x0000C148
		public static string GetDomainStr(string key, string uriPath)
		{
			string result = CacheHelper.Get(key) as string;
			if (result == null)
			{
				WebClient client = new WebClient();
				try
				{
					client.Encoding = Encoding.UTF8;
					result = client.DownloadString(uriPath);
				}
				catch
				{
					result = "暂时无法连接!";
				}
				CacheHelper.Insert(key, result, 60);
			}
			return result;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000DFA4 File Offset: 0x0000C1A4
		public static string FileSizeFormat(int _filesize)
		{
			int _maxByte = 1024;
			int _maxKByte = 1048576;
			int _maxMByte = 1073741824;
			if (_filesize < _maxByte)
			{
				return string.Format("{0}B", _filesize);
			}
			if (_filesize >= _maxByte && _filesize < _maxKByte)
			{
				return string.Format("{0}KB", _filesize / _maxByte);
			}
			if (_filesize >= _maxKByte && _filesize < _maxMByte)
			{
				return string.Format("{0}MB", _filesize / _maxKByte);
			}
			return string.Format("{0}GB", _filesize / _maxMByte);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000E020 File Offset: 0x0000C220
		public static void CookieWrite(string strName, string strValue)
		{
			HttpCookie cookie = HttpContext.Current.Request.Cookies[strName];
			if (cookie == null)
			{
				cookie = new HttpCookie(strName);
			}
			cookie.Value = strValue;
			HttpContext.Current.Response.AppendCookie(cookie);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000E064 File Offset: 0x0000C264
		public static void CookieWrite(string strName, string strValue, int expires)
		{
			HttpCookie cookie = HttpContext.Current.Request.Cookies[strName];
			if (cookie == null)
			{
				cookie = new HttpCookie(strName);
			}
			cookie.Value = strValue;
			cookie.Expires = DateTime.Now.AddMinutes((double)expires);
			HttpContext.Current.Response.AppendCookie(cookie);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000E0C0 File Offset: 0x0000C2C0
		public static void CookieWrite(string strName, string key, string strValue)
		{
			HttpCookie cookie = HttpContext.Current.Request.Cookies[strName];
			if (cookie == null)
			{
				cookie = new HttpCookie(strName);
			}
			cookie[key] = strValue;
			HttpContext.Current.Response.AppendCookie(cookie);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000E108 File Offset: 0x0000C308
		public static void CookieWrite(string strName, string key, string strValue, int expires)
		{
			HttpCookie cookie = HttpContext.Current.Request.Cookies[strName];
			if (cookie == null)
			{
				cookie = new HttpCookie(strName);
			}
			cookie[key] = strValue;
			cookie.Expires = DateTime.Now.AddMinutes((double)expires);
			HttpContext.Current.Response.AppendCookie(cookie);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000E164 File Offset: 0x0000C364
		public static string CookieGet(string strName)
		{
			if (HttpContext.Current.Request.Cookies != null && HttpContext.Current.Request.Cookies[strName] != null)
			{
				return HttpContext.Current.Request.Cookies[strName].Value.ToString();
			}
			return null;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000E1BC File Offset: 0x0000C3BC
		public static string CookieGet(string strName, string key)
		{
			if (HttpContext.Current.Request.Cookies != null && HttpContext.Current.Request.Cookies[strName] != null && HttpContext.Current.Request.Cookies[strName][key] != null)
			{
				return HttpContext.Current.Request.Cookies[strName][key].ToString();
			}
			return "";
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000E234 File Offset: 0x0000C434
		public static void CookieRemove(string strName)
		{
			HttpCookie col = HttpContext.Current.Request.Cookies[strName];
			if (col != null)
			{
				col.Expires = DateTime.Now.AddYears(-1);
				HttpContext.Current.Response.Cookies.Set(col);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000E283 File Offset: 0x0000C483
		public static string ReplaceStr(string originalStr, string oldStr, string newStr)
		{
			if (string.IsNullOrEmpty(oldStr))
			{
				return "";
			}
			return originalStr.Replace(oldStr, newStr);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000E29C File Offset: 0x0000C49C
		public static string OutPageList(int pageSize, int pageIndex, int totalCount, string linkUrl, int centSize)
		{
			if (totalCount < 1 || pageSize < 1)
			{
				return "";
			}
			int pageCount = totalCount / pageSize;
			if (pageCount < 1)
			{
				return "";
			}
			if (totalCount % pageSize > 0)
			{
				pageCount++;
			}
			if (pageCount <= 1)
			{
				return "";
			}
			StringBuilder pageStr = new StringBuilder();
			string pageId = "__id__";
			string firstBtn = "<a href=\"" + Utils.ReplaceStr(linkUrl, pageId, (pageIndex - 1).ToString()) + "\">«上一页</a>";
			string lastBtn = "<a href=\"" + Utils.ReplaceStr(linkUrl, pageId, (pageIndex + 1).ToString()) + "\">下一页»</a>";
			string firstStr = "<a href=\"" + Utils.ReplaceStr(linkUrl, pageId, "1") + "\">1</a>";
			string lastStr = string.Concat(new string[]
			{
				"<a href=\"",
				Utils.ReplaceStr(linkUrl, pageId, pageCount.ToString()),
				"\">",
				pageCount.ToString(),
				"</a>"
			});
			if (pageIndex <= 1)
			{
				firstBtn = "<span class=\"disabled\">«上一页</span>";
			}
			if (pageIndex >= pageCount)
			{
				lastBtn = "<span class=\"disabled\">下一页»</span>";
			}
			if (pageIndex == 1)
			{
				firstStr = "<span class=\"current\">1</span>";
			}
			if (pageIndex == pageCount)
			{
				lastStr = "<span class=\"current\">" + pageCount.ToString() + "</span>";
			}
			int firstNum = pageIndex - centSize / 2;
			if (pageIndex < centSize)
			{
				firstNum = 2;
			}
			int lastNum = pageIndex + centSize - (centSize / 2 + 1);
			if (lastNum >= pageCount)
			{
				lastNum = pageCount - 1;
			}
			pageStr.Append("<span>共" + totalCount.ToString() + "记录</span>");
			pageStr.Append(firstBtn + firstStr);
			if (pageIndex >= centSize)
			{
				pageStr.Append("<span>...</span>\n");
			}
			for (int i = firstNum; i <= lastNum; i++)
			{
				if (i == pageIndex)
				{
					pageStr.Append("<span class=\"current\">" + i.ToString() + "</span>");
				}
				else
				{
					pageStr.Append(string.Concat(new string[]
					{
						"<a href=\"",
						Utils.ReplaceStr(linkUrl, pageId, i.ToString()),
						"\">",
						i.ToString(),
						"</a>"
					}));
				}
			}
			if (pageCount - pageIndex > centSize - centSize / 2)
			{
				pageStr.Append("<span>...</span>");
			}
			pageStr.Append(lastStr + lastBtn);
			return pageStr.ToString();
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000E4D2 File Offset: 0x0000C6D2
		public static string UrlEncode(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return "";
			}
			str = str.Replace("'", "");
			return HttpContext.Current.Server.UrlEncode(str);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000E504 File Offset: 0x0000C704
		public static string UrlDecode(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return "";
			}
			return HttpContext.Current.Server.UrlDecode(str);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000E524 File Offset: 0x0000C724
		public static string CombUrlTxt(string _url, string _keys, params string[] _values)
		{
			StringBuilder urlParams = new StringBuilder();
			try
			{
				string[] keyArr = _keys.Split(new char[]
				{
					'&'
				});
				for (int i = 0; i < keyArr.Length; i++)
				{
					if (!string.IsNullOrEmpty(_values[i]) && _values[i] != "0")
					{
						_values[i] = Utils.UrlEncode(_values[i]);
						urlParams.Append(string.Format(keyArr[i], _values) + "&");
					}
				}
				if (!string.IsNullOrEmpty(urlParams.ToString()) && _url.IndexOf("?") == -1)
				{
					urlParams.Insert(0, "?");
				}
			}
			catch
			{
				return _url;
			}
			return _url + Utils.DelLastChar(urlParams.ToString(), "&");
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000E5F0 File Offset: 0x0000C7F0
		public static string HttpPost(string url, string param)
		{
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
			request.Method = "POST";
			request.ContentType = "application/x-www-form-urlencoded";
			request.Accept = "*/*";
			request.Timeout = 15000;
			request.AllowAutoRedirect = false;
			string responseStr = null;
			try
			{
				StreamWriter streamWriter = new StreamWriter(request.GetRequestStream());
				streamWriter.Write(param);
				streamWriter.Close();
				WebResponse response = request.GetResponse();
				if (response != null)
				{
					StreamReader streamReader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
					responseStr = streamReader.ReadToEnd();
					streamReader.Close();
				}
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
			}
			return responseStr;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
		public static string HttpGet(string url)
		{
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
			request.Method = "GET";
			request.Accept = "*/*";
			request.Timeout = 15000;
			request.AllowAutoRedirect = false;
			string responseStr = null;
			try
			{
				WebResponse response = request.GetResponse();
				if (response != null)
				{
					StreamReader streamReader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
					responseStr = streamReader.ReadToEnd();
					streamReader.Close();
				}
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
			}
			return responseStr;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000E738 File Offset: 0x0000C938
		public static string UrlExecute(string urlPath)
		{
			if (string.IsNullOrEmpty(urlPath))
			{
				return "error";
			}
			StringWriter sw = new StringWriter();
			string result;
			try
			{
				HttpContext.Current.Server.Execute(urlPath, sw);
				result = sw.ToString();
			}
			catch (Exception)
			{
				result = "error";
			}
			finally
			{
				sw.Close();
				sw.Dispose();
			}
			return result;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000E7A8 File Offset: 0x0000C9A8
		public static Dictionary<string, string> ActionType()
		{
			return new Dictionary<string, string>
			{
				{
					"All",
					"所有"
				},
				{
					"Show",
					"显示"
				},
				{
					"View",
					"查看"
				},
				{
					"Detail",
					"详情"
				},
				{
					"Add",
					"添加"
				},
				{
					"Edit",
					"修改"
				},
				{
					"Delete",
					"删除"
				},
				{
					"Audit",
					"审核"
				},
				{
					"Reply",
					"回复"
				},
				{
					"Confirm",
					"确认"
				},
				{
					"Cancel",
					"取消"
				},
				{
					"Invalid",
					"作废"
				},
				{
					"Build",
					"生成"
				},
				{
					"Instal",
					"安装"
				},
				{
					"Unload",
					"卸载"
				},
				{
					"Update",
					"更新"
				},
				{
					"Login",
					"登录"
				},
				{
					"Logout",
					"退出登录"
				},
				{
					"Back",
					"备份"
				},
				{
					"Restore",
					"还原"
				},
				{
					"Replace",
					"替换"
				},
				{
					"Copy",
					"复制"
				},
				{
					"MoveUp",
					"上移"
				},
				{
					"MoveDown",
					"下移"
				},
				{
					"ColumnAuth",
					"栏目权限"
				}
			};
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000E94C File Offset: 0x0000CB4C
		public static string GetUrlExtension(string urlPage, string staticExtension)
		{
			int indexNum = urlPage.LastIndexOf('.');
			if (indexNum > 0)
			{
				return urlPage.Replace(urlPage.Substring(indexNum), "." + staticExtension);
			}
			return urlPage;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000E980 File Offset: 0x0000CB80
		public static string GetUrlExtension(string urlPage, string staticExtension, bool defaultVal)
		{
			int indexNum = urlPage.LastIndexOf('.');
			if (indexNum > 0)
			{
				return urlPage.Replace(urlPage.Substring(indexNum), "." + staticExtension);
			}
			if (!defaultVal)
			{
				return urlPage;
			}
			if (urlPage.EndsWith("/"))
			{
				return urlPage + "index." + staticExtension;
			}
			return urlPage + "/index." + staticExtension;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000E9E0 File Offset: 0x0000CBE0
		public static string GetBrowserByUserAgent(string userAgent)
		{
			userAgent = userAgent.ToLower();
			string _browser;
			if (userAgent.IndexOf("chrome") > -1 && userAgent.IndexOf("safari") > -1 && userAgent.IndexOf("edg") == -1)
			{
				string ver = new Regex("chrome\\/([\\d.]+)", RegexOptions.IgnoreCase).Match(userAgent).Groups[1].Value;
				_browser = "Google Chrome " + ver;
			}
			else if (userAgent.IndexOf("firefox") > -1)
			{
				string ver2 = new Regex("firefox\\/([\\d.]+)", RegexOptions.IgnoreCase).Match(userAgent).Groups[1].Value;
				_browser = "Mozilla Firefox " + ver2;
			}
			else if (userAgent.IndexOf("safari") > -1 && userAgent.IndexOf("chrome") == -1 && userAgent.IndexOf("edg") == -1)
			{
				string ver3 = new Regex("version\\/([\\d.]+)", RegexOptions.IgnoreCase).Match(userAgent).Groups[1].Value;
				_browser = "Apple Safari " + ver3;
			}
			else if (userAgent.IndexOf("edg") > -1)
			{
				string ver4 = new Regex("edg\\/([\\d.]+)", RegexOptions.IgnoreCase).Match(userAgent).Groups[1].Value;
				_browser = "Microsoft Edge " + ver4;
			}
			else if (userAgent.IndexOf("opera") > -1 || userAgent.IndexOf("opr") > -1)
			{
				string ver5 = new Regex("opera\\/([\\d.]+)", RegexOptions.IgnoreCase).Match(userAgent).Groups[1].Value;
				_browser = "Opera " + ver5;
			}
			else if (userAgent.IndexOf("ubrowser") > -1)
			{
				string ver6 = new Regex("ubrowser\\/([\\d.]+)", RegexOptions.IgnoreCase).Match(userAgent).Groups[1].Value;
				_browser = "UC Browser " + ver6;
			}
			else if (userAgent.IndexOf("qqbrowser") > -1)
			{
				string ver7 = new Regex("qqbrowser\\/([\\d.]+)", RegexOptions.IgnoreCase).Match(userAgent).Groups[1].Value;
				_browser = "QQ Browser " + ver7;
			}
			else if (userAgent.IndexOf("micromessenger") > -1)
			{
				_browser = "weixin";
			}
			else if (userAgent.IndexOf("trident") > -1 && userAgent.IndexOf("rv:11.0") > -1)
			{
				_browser = "IE 11";
			}
			else if (userAgent.IndexOf("compatible") > -1 && userAgent.IndexOf("msie") > -1)
			{
				string ver8 = new Regex("msie (\\d+\\.\\d+);").Match(userAgent).Groups[1].Value;
				if (ver8 == "7")
				{
					_browser = "IE 7";
				}
				else if (ver8 == "8")
				{
					_browser = "IE 8";
				}
				else if (ver8 == "9")
				{
					_browser = "IE 9";
				}
				else
				{
					if (!(ver8 == "10"))
					{
						return "IE";
					}
					_browser = "IE 10";
				}
			}
			else
			{
				_browser = "未知浏览器";
			}
			return _browser;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000ECFC File Offset: 0x0000CEFC
		public static string GetOSNameByUserAgent(string userAgent)
		{
			string osVersion;
			if (userAgent.Contains("NT 10.0"))
			{
				osVersion = "Windows 10";
			}
			else if (userAgent.Contains("NT 6.3"))
			{
				osVersion = "Windows 8.1";
			}
			else if (userAgent.Contains("NT 6.2"))
			{
				osVersion = "Windows 8";
			}
			else if (userAgent.Contains("NT 6.1"))
			{
				osVersion = "Windows 7";
			}
			else if (userAgent.Contains("NT 6.1"))
			{
				osVersion = "Windows 7";
			}
			else if (userAgent.Contains("NT 6.0"))
			{
				osVersion = "Windows Vista/Server 2008";
			}
			else if (userAgent.Contains("NT 5.2"))
			{
				if (userAgent.Contains("64"))
				{
					osVersion = "Windows XP";
				}
				else
				{
					osVersion = "Windows Server 2003";
				}
			}
			else if (userAgent.Contains("NT 5.1"))
			{
				osVersion = "Windows XP";
			}
			else if (userAgent.Contains("NT 5"))
			{
				osVersion = "Windows 2000";
			}
			else if (userAgent.Contains("NT 4"))
			{
				osVersion = "Windows NT4";
			}
			else if (userAgent.Contains("Me"))
			{
				osVersion = "Windows Me";
			}
			else if (userAgent.Contains("98"))
			{
				osVersion = "Windows 98";
			}
			else if (userAgent.Contains("95"))
			{
				osVersion = "Windows 95";
			}
			else if (userAgent.Contains("Mac"))
			{
				osVersion = "Mac";
			}
			else if (userAgent.Contains("Unix"))
			{
				osVersion = "UNIX";
			}
			else if (userAgent.Contains("Linux"))
			{
				osVersion = "Linux";
			}
			else if (userAgent.Contains("SunOS"))
			{
				osVersion = "SunOS";
			}
			else
			{
				osVersion = HttpContext.Current.Request.Browser.Platform;
			}
			if (userAgent.Contains("Win64") || userAgent.Contains("WOW64"))
			{
				osVersion += " x64";
			}
			else if (userAgent.Contains("Win32") || userAgent.Contains("WOW32"))
			{
				osVersion += " x86";
			}
			return osVersion;
		}
	}
}
