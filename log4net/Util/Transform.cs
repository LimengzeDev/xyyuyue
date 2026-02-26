using System;
using System.Text.RegularExpressions;
using System.Xml;

namespace log4net.Util
{
	// Token: 0x02000116 RID: 278
	public sealed class Transform
	{
		// Token: 0x0600081B RID: 2075 RVA: 0x00020391 File Offset: 0x0001E591
		private Transform()
		{
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0002039C File Offset: 0x0001E59C
		public static void WriteEscapedXmlString(XmlWriter writer, string textData, string invalidCharReplacement)
		{
			string text = Transform.MaskXmlInvalidCharacters(textData, invalidCharReplacement);
			int num = 12 * (1 + Transform.CountSubstrings(text, "]]>"));
			int num2 = 3 * (Transform.CountSubstrings(text, "<") + Transform.CountSubstrings(text, ">")) + 4 * Transform.CountSubstrings(text, "&");
			if (num2 <= num)
			{
				writer.WriteString(text);
			}
			else
			{
				int i = text.IndexOf("]]>");
				if (i < 0)
				{
					writer.WriteCData(text);
				}
				else
				{
					int num3 = 0;
					while (i > -1)
					{
						writer.WriteCData(text.Substring(num3, i - num3));
						if (i == text.Length - 3)
						{
							num3 = text.Length;
							writer.WriteString("]]>");
							break;
						}
						writer.WriteString("]]");
						num3 = i + 2;
						i = text.IndexOf("]]>", num3);
					}
					if (num3 < text.Length)
					{
						writer.WriteCData(text.Substring(num3));
					}
				}
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x000204C4 File Offset: 0x0001E6C4
		public static string MaskXmlInvalidCharacters(string textData, string mask)
		{
			return Transform.INVALIDCHARS.Replace(textData, mask);
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x000204E4 File Offset: 0x0001E6E4
		private static int CountSubstrings(string text, string substring)
		{
			int num = 0;
			int i = 0;
			int length = text.Length;
			int length2 = substring.Length;
			int result;
			if (length == 0)
			{
				result = 0;
			}
			else if (length2 == 0)
			{
				result = 0;
			}
			else
			{
				while (i < length)
				{
					int num2 = text.IndexOf(substring, i);
					if (num2 == -1)
					{
						break;
					}
					num++;
					i = num2 + length2;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x040002F9 RID: 761
		private const string CDATA_END = "]]>";

		// Token: 0x040002FA RID: 762
		private const string CDATA_UNESCAPABLE_TOKEN = "]]";

		// Token: 0x040002FB RID: 763
		private static Regex INVALIDCHARS = new Regex("[^\\x09\\x0A\\x0D\\x20-\\uD7FF\\uE000-\\uFFFD]", RegexOptions.Compiled);
	}
}
