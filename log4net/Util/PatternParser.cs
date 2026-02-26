using System;
using System.Collections;
using System.Globalization;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x02000106 RID: 262
	public sealed class PatternParser
	{
		// Token: 0x06000788 RID: 1928 RVA: 0x0001E113 File Offset: 0x0001C313
		public PatternParser(string pattern)
		{
			this.m_pattern = pattern;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0001E130 File Offset: 0x0001C330
		public PatternConverter Parse()
		{
			string[] matches = this.BuildCache();
			this.ParseInternal(this.m_pattern, matches);
			return this.m_head;
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0001E160 File Offset: 0x0001C360
		public Hashtable PatternConverters
		{
			get
			{
				return this.m_patternConverters;
			}
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0001E178 File Offset: 0x0001C378
		private string[] BuildCache()
		{
			string[] array = new string[this.m_patternConverters.Keys.Count];
			this.m_patternConverters.Keys.CopyTo(array, 0);
			Array.Sort(array, 0, array.Length, PatternParser.StringLengthComparer.Instance);
			return array;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0001E1C4 File Offset: 0x0001C3C4
		private void ParseInternal(string pattern, string[] matches)
		{
			int i = 0;
			while (i < pattern.Length)
			{
				int num = pattern.IndexOf('%', i);
				if (num < 0 || num == pattern.Length - 1)
				{
					this.ProcessLiteral(pattern.Substring(i));
					i = pattern.Length;
				}
				else if (pattern[num + 1] == '%')
				{
					this.ProcessLiteral(pattern.Substring(i, num - i + 1));
					i = num + 2;
				}
				else
				{
					this.ProcessLiteral(pattern.Substring(i, num - i));
					i = num + 1;
					FormattingInfo formattingInfo = new FormattingInfo();
					if (i < pattern.Length)
					{
						if (pattern[i] == '-')
						{
							formattingInfo.LeftAlign = true;
							i++;
						}
					}
					while (i < pattern.Length && char.IsDigit(pattern[i]))
					{
						if (formattingInfo.Min < 0)
						{
							formattingInfo.Min = 0;
						}
						formattingInfo.Min = formattingInfo.Min * 10 + int.Parse(pattern[i].ToString(CultureInfo.InvariantCulture), NumberFormatInfo.InvariantInfo);
						i++;
					}
					if (i < pattern.Length)
					{
						if (pattern[i] == '.')
						{
							i++;
						}
					}
					while (i < pattern.Length && char.IsDigit(pattern[i]))
					{
						if (formattingInfo.Max == 2147483647)
						{
							formattingInfo.Max = 0;
						}
						formattingInfo.Max = formattingInfo.Max * 10 + int.Parse(pattern[i].ToString(CultureInfo.InvariantCulture), NumberFormatInfo.InvariantInfo);
						i++;
					}
					int num2 = pattern.Length - i;
					for (int j = 0; j < matches.Length; j++)
					{
						if (matches[j].Length <= num2)
						{
							if (string.Compare(pattern, i, matches[j], 0, matches[j].Length, false, CultureInfo.InvariantCulture) == 0)
							{
								i += matches[j].Length;
								string option = null;
								if (i < pattern.Length)
								{
									if (pattern[i] == '{')
									{
										i++;
										int num3 = pattern.IndexOf('}', i);
										if (num3 >= 0)
										{
											option = pattern.Substring(i, num3 - i);
											i = num3 + 1;
										}
									}
								}
								this.ProcessConverter(matches[j], option, formattingInfo);
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0001E4B4 File Offset: 0x0001C6B4
		private void ProcessLiteral(string text)
		{
			if (text.Length > 0)
			{
				this.ProcessConverter("literal", text, new FormattingInfo());
			}
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x0001E4E8 File Offset: 0x0001C6E8
		private void ProcessConverter(string converterName, string option, FormattingInfo formattingInfo)
		{
			LogLog.Debug(PatternParser.declaringType, string.Concat(new object[]
			{
				"Converter [",
				converterName,
				"] Option [",
				option,
				"] Format [min=",
				formattingInfo.Min,
				",max=",
				formattingInfo.Max,
				",leftAlign=",
				formattingInfo.LeftAlign,
				"]"
			}));
			ConverterInfo converterInfo = (ConverterInfo)this.m_patternConverters[converterName];
			if (converterInfo == null)
			{
				LogLog.Error(PatternParser.declaringType, "Unknown converter name [" + converterName + "] in conversion pattern.");
			}
			else
			{
				PatternConverter patternConverter = null;
				try
				{
					patternConverter = (PatternConverter)Activator.CreateInstance(converterInfo.Type);
				}
				catch (Exception ex)
				{
					LogLog.Error(PatternParser.declaringType, "Failed to create instance of Type [" + converterInfo.Type.FullName + "] using default constructor. Exception: " + ex.ToString());
				}
				patternConverter.FormattingInfo = formattingInfo;
				patternConverter.Option = option;
				patternConverter.Properties = converterInfo.Properties;
				IOptionHandler optionHandler = patternConverter as IOptionHandler;
				if (optionHandler != null)
				{
					optionHandler.ActivateOptions();
				}
				this.AddConverter(patternConverter);
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0001E65C File Offset: 0x0001C85C
		private void AddConverter(PatternConverter pc)
		{
			if (this.m_head == null)
			{
				this.m_tail = pc;
				this.m_head = pc;
			}
			else
			{
				this.m_tail = this.m_tail.SetNext(pc);
			}
		}

		// Token: 0x040002D4 RID: 724
		private const char ESCAPE_CHAR = '%';

		// Token: 0x040002D5 RID: 725
		private PatternConverter m_head;

		// Token: 0x040002D6 RID: 726
		private PatternConverter m_tail;

		// Token: 0x040002D7 RID: 727
		private string m_pattern;

		// Token: 0x040002D8 RID: 728
		private Hashtable m_patternConverters = new Hashtable();

		// Token: 0x040002D9 RID: 729
		private static readonly Type declaringType = typeof(PatternParser);

		// Token: 0x02000107 RID: 263
		private sealed class StringLengthComparer : IComparer
		{
			// Token: 0x06000791 RID: 1937 RVA: 0x0001E6B3 File Offset: 0x0001C8B3
			private StringLengthComparer()
			{
			}

			// Token: 0x06000792 RID: 1938 RVA: 0x0001E6C0 File Offset: 0x0001C8C0
			public int Compare(object x, object y)
			{
				string text = x as string;
				string text2 = y as string;
				int result;
				if (text == null && text2 == null)
				{
					result = 0;
				}
				else if (text == null)
				{
					result = 1;
				}
				else if (text2 == null)
				{
					result = -1;
				}
				else
				{
					result = text2.Length.CompareTo(text.Length);
				}
				return result;
			}

			// Token: 0x040002DA RID: 730
			public static readonly PatternParser.StringLengthComparer Instance = new PatternParser.StringLengthComparer();
		}
	}
}
