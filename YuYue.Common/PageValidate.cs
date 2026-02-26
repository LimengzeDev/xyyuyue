using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

namespace YuYue.Common
{
	// Token: 0x02000018 RID: 24
	public class PageValidate
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00006464 File Offset: 0x00004664
		public static string FetchInputDigit(HttpRequest req, string inputKey, int maxLen)
		{
			string retVal = string.Empty;
			if (inputKey != null && inputKey != string.Empty)
			{
				retVal = req.QueryString[inputKey];
				if (retVal == null)
				{
					retVal = req.Form[inputKey];
				}
				if (retVal != null)
				{
					retVal = PageValidate.SqlText(retVal, maxLen);
					if (!PageValidate.IsNumber(retVal))
					{
						retVal = string.Empty;
					}
				}
			}
			if (retVal == null)
			{
				retVal = string.Empty;
			}
			return retVal;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000064C7 File Offset: 0x000046C7
		public static bool IsNumber(string inputData)
		{
			return PageValidate.RegNumber.Match(inputData).Success;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000064D9 File Offset: 0x000046D9
		public static bool IsDateTime(string inputData)
		{
			return PageValidate.RegDateTime1.Match(inputData).Success || PageValidate.RegDateTime2.Match(inputData).Success || PageValidate.RegDateTime3.Match(inputData).Success;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00006518 File Offset: 0x00004718
		public static bool IsNumberSign(string inputData)
		{
			return PageValidate.RegNumberSign.Match(inputData).Success;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000652A File Offset: 0x0000472A
		public static bool IsDecimal(string inputData)
		{
			return PageValidate.RegDecimal.Match(inputData).Success;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000653C File Offset: 0x0000473C
		public static bool IsDecimalSign(string inputData)
		{
			return PageValidate.RegDecimalSign.Match(inputData).Success;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000654E File Offset: 0x0000474E
		public static bool IsHasCHZN(string inputData)
		{
			return PageValidate.RegCHZN.Match(inputData).Success;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00006560 File Offset: 0x00004760
		public static bool IsEmail(string inputData)
		{
			return PageValidate.RegEmail.Match(inputData).Success;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00006572 File Offset: 0x00004772
		public static string SqlText(string sqlInput, int maxLength)
		{
			if (sqlInput != null && sqlInput != string.Empty)
			{
				sqlInput = sqlInput.Trim();
				if (sqlInput.Length > maxLength)
				{
					sqlInput = sqlInput.Substring(0, maxLength);
				}
			}
			return sqlInput;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000065A0 File Offset: 0x000047A0
		public static string HtmlEncode(string inputData)
		{
			return HttpUtility.HtmlEncode(inputData);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000065A8 File Offset: 0x000047A8
		public static void SetLabel(Label lbl, string txtInput)
		{
			lbl.Text = PageValidate.HtmlEncode(txtInput);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000065B6 File Offset: 0x000047B6
		public static void SetLabel(Label lbl, object inputObj)
		{
			PageValidate.SetLabel(lbl, inputObj.ToString());
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000065C4 File Offset: 0x000047C4
		public static string InputText(string inputString, int maxLength)
		{
			StringBuilder retVal = new StringBuilder();
			if (inputString != null && inputString != string.Empty)
			{
				inputString = inputString.Trim();
				if (inputString.Length > maxLength)
				{
					inputString = inputString.Substring(0, maxLength);
				}
				for (int i = 0; i < inputString.Length; i++)
				{
					char c = inputString[i];
					if (c != '"')
					{
						if (c != '<')
						{
							if (c != '>')
							{
								retVal.Append(inputString[i]);
							}
							else
							{
								retVal.Append("&gt;");
							}
						}
						else
						{
							retVal.Append("&lt;");
						}
					}
					else
					{
						retVal.Append("&quot;");
					}
				}
				retVal.Replace("'", " ");
			}
			return retVal.ToString();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00006684 File Offset: 0x00004884
		public static string Encode(string str)
		{
			str = str.Replace("&", "&amp;");
			str = str.Replace("'", "''");
			str = str.Replace("\"", "&quot;");
			str = str.Replace(" ", "&nbsp;");
			str = str.Replace("<", "&lt;");
			str = str.Replace(">", "&gt;");
			str = str.Replace("\n", "<br>");
			return str;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00006710 File Offset: 0x00004910
		public static string Decode(string str)
		{
			str = str.Replace("<br>", "\n");
			str = str.Replace("&gt;", ">");
			str = str.Replace("&lt;", "<");
			str = str.Replace("&nbsp;", " ");
			str = str.Replace("&quot;", "\"");
			return str;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00006778 File Offset: 0x00004978
		public static string RemoveHtmlTag(string strHtml)
		{
			return new Regex("<.+?>", RegexOptions.IgnoreCase).Replace(strHtml, "");
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00006790 File Offset: 0x00004990
		public bool CheckIdNumber(string strIdNumber, int intIdNumberLength)
		{
			bool Legal;
			if (intIdNumberLength < 18 || intIdNumberLength > 18)
			{
				Legal = false;
			}
			else if (!Regex.IsMatch(strIdNumber.Substring(0, 16), "^-?\\d+$"))
			{
				Legal = false;
			}
			else
			{
				int SUM = 0;
				int[] WI = new int[]
				{
					7,
					9,
					10,
					5,
					8,
					4,
					2,
					1,
					6,
					3,
					7,
					9,
					10,
					5,
					8,
					4,
					2
				};
				for (int i = 0; i < intIdNumberLength - 1; i++)
				{
					SUM += Convert.ToInt32(strIdNumber.Substring(i, 1)) * WI[i];
				}
				string Flag = "";
				switch (SUM % 11)
				{
				case 0:
					Flag = "1";
					break;
				case 1:
					Flag = "0";
					break;
				case 2:
					Flag = "X";
					break;
				case 3:
					Flag = "9";
					break;
				case 4:
					Flag = "8";
					break;
				case 5:
					Flag = "7";
					break;
				case 6:
					Flag = "6";
					break;
				case 7:
					Flag = "5";
					break;
				case 8:
					Flag = "4";
					break;
				case 9:
					Flag = "3";
					break;
				case 10:
					Flag = "2";
					break;
				}
				Legal = (Flag == strIdNumber.Substring(17, 1));
			}
			return Legal;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000068B6 File Offset: 0x00004AB6
		public static bool CheckIDCard(string Id)
		{
			if (Id.Length == 18)
			{
				return PageValidate.CheckIDCard18(Id);
			}
			return Id.Length == 15 && PageValidate.CheckIDCard15(Id);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000068DC File Offset: 0x00004ADC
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
			return DateTime.TryParse(s, out time);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006980 File Offset: 0x00004B80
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

		// Token: 0x060000D1 RID: 209 RVA: 0x00006A00 File Offset: 0x00004C00
		public static string SafeLongFilter(string text, long defaultValue, char split = ',')
		{
			if (text.Trim().Length < 1)
			{
				return defaultValue.ToString(CultureInfo.InvariantCulture);
			}
			string[] tmpSplit = text.Split(new char[]
			{
				split
			}, StringSplitOptions.RemoveEmptyEntries);
			if (tmpSplit.Length < 1)
			{
				return defaultValue.ToString(CultureInfo.InvariantCulture);
			}
			for (int i = 0; i < tmpSplit.Length; i++)
			{
				long tmp;
				if (long.TryParse(tmpSplit[i], out tmp))
				{
					tmpSplit[i] = tmp.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					tmpSplit[i] = defaultValue.ToString(CultureInfo.InvariantCulture);
				}
			}
			return string.Join(split.ToString(CultureInfo.InvariantCulture), tmpSplit);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006A99 File Offset: 0x00004C99
		public static bool IsMobilePhone(object MobilePhone)
		{
			return MobilePhone != null && MobilePhone.ToString() != "" && Regex.IsMatch(MobilePhone.ToString().Trim(), "^[1][3-9][0-9]{9}$");
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006AC8 File Offset: 0x00004CC8
		public static bool IsMobile(HttpRequest Request)
		{
			string str_u = Request.ServerVariables["HTTP_USER_AGENT"];
			Regex regex = new Regex("android.+mobile|avantgo|bada\\/|blackberry|blazer|compal|elaine|fennec|hiptop|iemobile|ip(hone|od)|iris|kindle|lge |maemo|midp|mmp|netfront|opera m(ob|in)i|palm( os)?|phone|p(ixi|re)\\/|plucker|pocket|psp|symbian|treo|up\\.(browser|link)|vodafone|wap|windows (ce|phone)|xda|xiino", RegexOptions.IgnoreCase | RegexOptions.Multiline);
			Regex v = new Regex("1207|6310|6590|3gso|4thp|50[1-6]i|770s|802s|a wa|abac|ac(er|oo|s\\-)|ai(ko|rn)|al(av|ca|co)|amoi|an(ex|ny|yw)|aptu|ar(ch|go)|as(te|us)|attw|au(di|\\-m|r |s )|avan|be(ck|ll|nq)|bi(lb|rd)|bl(ac|az)|br(e|v)w|bumb|bw\\-(n|u)|c55\\/|capi|ccwa|cdm\\-|cell|chtm|cldc|cmd\\-|co(mp|nd)|craw|da(it|ll|ng)|dbte|dc\\-s|devi|dica|dmob|do(c|p)o|ds(12|\\-d)|el(49|ai)|em(l2|ul)|er(ic|k0)|esl8|ez([4-7]0|os|wa|ze)|fetc|fly(\\-|_)|g1 u|g560|gene|gf\\-5|g\\-mo|go(\\.w|od)|gr(ad|un)|haie|hcit|hd\\-(m|p|t)|hei\\-|hi(pt|ta)|hp( i|ip)|hs\\-c|ht(c(\\-| |_|a|g|p|s|t)|tp)|hu(aw|tc)|i\\-(20|go|ma)|i230|iac( |\\-|\\/)|ibro|idea|ig01|ikom|im1k|inno|ipaq|iris|ja(t|v)a|jbro|jemu|jigs|kddi|keji|kgt( |\\/)|klon|kpt |kwc\\-|kyo(c|k)|le(no|xi)|lg( g|\\/(k|l|u)|50|54|\\-[a-w])|libw|lynx|m1\\-w|m3ga|m50\\/|ma(te|ui|xo)|mc(01|21|ca)|m\\-cr|me(di|rc|ri)|mi(o8|oa|ts)|mmef|mo(01|02|bi|de|do|t(\\-| |o|v)|zz)|mt(50|p1|v )|mwbp|mywa|n10[0-2]|n20[2-3]|n30(0|2)|n50(0|2|5)|n7(0(0|1)|10)|ne((c|m)\\-|on|tf|wf|wg|wt)|nok(6|i)|nzph|o2im|op(ti|wv)|oran|owg1|p800|pan(a|d|t)|pdxg|pg(13|\\-([1-8]|c))|phil|pire|pl(ay|uc)|pn\\-2|po(ck|rt|se)|prox|psio|pt\\-g|qa\\-a|qc(07|12|21|32|60|\\-[2-7]|i\\-)|qtek|r380|r600|raks|rim9|ro(ve|zo)|s55\\/|sa(ge|ma|mm|ms|ny|va)|sc(01|h\\-|oo|p\\-)|sdk\\/|se(c(\\-|0|1)|47|mc|nd|ri)|sgh\\-|shar|sie(\\-|m)|sk\\-0|sl(45|id)|sm(al|ar|b3|it|t5)|so(ft|ny)|sp(01|h\\-|v\\-|v )|sy(01|mb)|t2(18|50)|t6(00|10|18)|ta(gt|lk)|tcl\\-|tdg\\-|tel(i|m)|tim\\-|t\\-mo|to(pl|sh)|ts(70|m\\-|m3|m5)|tx\\-9|up(\\.b|g1|si)|utst|v400|v750|veri|vi(rg|te)|vk(40|5[0-3]|\\-v)|vm40|voda|vulc|vx(52|53|60|61|70|80|81|83|85|98)|w3c(\\-| )|webc|whit|wi(g |nc|nw)|wmlb|wonu|x700|yas\\-|your|zeto|zte\\-", RegexOptions.IgnoreCase | RegexOptions.Multiline);
			return regex.IsMatch(str_u) || v.IsMatch(str_u.Substring(0, 4));
		}

		// Token: 0x04000057 RID: 87
		private static Regex RegNumber = new Regex("^[0-9]+$");

		// Token: 0x04000058 RID: 88
		private static Regex RegNumberSign = new Regex("^[+-]?[0-9]+$");

		// Token: 0x04000059 RID: 89
		private static Regex RegDecimal = new Regex("^[0-9]+[.]?[0-9]+$");

		// Token: 0x0400005A RID: 90
		private static Regex RegDecimalSign = new Regex("^[+-]?[0-9]+[.]?[0-9]+$");

		// Token: 0x0400005B RID: 91
		private static Regex RegEmail = new Regex("^[\\w-]+@[\\w-]+\\.(com|net|org|edu|mil|tv|biz|info)$");

		// Token: 0x0400005C RID: 92
		private static Regex RegCHZN = new Regex("[一-龥]");

		// Token: 0x0400005D RID: 93
		private static Regex RegDateTime1 = new Regex("[0-9]{4}\\-[0-9]{1,2}\\-[0-9]{1,2} [0-9]{2}\\:[0-9]{2}\\:[0-9]{2}");

		// Token: 0x0400005E RID: 94
		private static Regex RegDateTime2 = new Regex("^((((1[6-9]|[2-9]\\d)\\d{2})-(0?[13578]|1[02])-(0?[1-9]|[12]\\d|3[01]))|(((1[6-9]|[2-9]\\d)\\d{2})-(0?[13456789]|1[012])-(0?[1-9]|[12]\\d|30))|(((1[6-9]|[2-9]\\d)\\d{2})-0?2-(0?[1-9]|1\\d|2[0-8]))|(((1[6-9]|[2-9]\\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))-0?2-29-))$");

		// Token: 0x0400005F RID: 95
		private static Regex RegDateTime3 = new Regex("=/^((20|21|22|23|[0-1]\\d)\\:[0-5][0-9])(\\:[0-5][0-9])?$/");
	}
}
