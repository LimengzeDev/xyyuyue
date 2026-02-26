using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using log4net.Repository;

namespace log4net.Util
{
	// Token: 0x02000089 RID: 137
	public abstract class PatternConverter
	{
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x00012508 File Offset: 0x00010708
		public virtual PatternConverter Next
		{
			get
			{
				return this.m_next;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00012520 File Offset: 0x00010720
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x00012549 File Offset: 0x00010749
		public virtual FormattingInfo FormattingInfo
		{
			get
			{
				return new FormattingInfo(this.m_min, this.m_max, this.m_leftAlign);
			}
			set
			{
				this.m_min = value.Min;
				this.m_max = value.Max;
				this.m_leftAlign = value.LeftAlign;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00012570 File Offset: 0x00010770
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x00012588 File Offset: 0x00010788
		public virtual string Option
		{
			get
			{
				return this.m_option;
			}
			set
			{
				this.m_option = value;
			}
		}

		// Token: 0x06000473 RID: 1139
		protected abstract void Convert(TextWriter writer, object state);

		// Token: 0x06000474 RID: 1140 RVA: 0x00012594 File Offset: 0x00010794
		public virtual PatternConverter SetNext(PatternConverter patternConverter)
		{
			this.m_next = patternConverter;
			return this.m_next;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000125B4 File Offset: 0x000107B4
		public virtual void Format(TextWriter writer, object state)
		{
			if (this.m_min < 0 && this.m_max == 2147483647)
			{
				this.Convert(writer, state);
			}
			else
			{
				string value = null;
				int num;
				lock (this.m_formatWriter)
				{
					this.m_formatWriter.Reset(1024, 256);
					this.Convert(this.m_formatWriter, state);
					StringBuilder stringBuilder = this.m_formatWriter.GetStringBuilder();
					num = stringBuilder.Length;
					if (num > this.m_max)
					{
						value = stringBuilder.ToString(num - this.m_max, this.m_max);
						num = this.m_max;
					}
					else
					{
						value = stringBuilder.ToString();
					}
				}
				if (num < this.m_min)
				{
					if (this.m_leftAlign)
					{
						writer.Write(value);
						PatternConverter.SpacePad(writer, this.m_min - num);
					}
					else
					{
						PatternConverter.SpacePad(writer, this.m_min - num);
						writer.Write(value);
					}
				}
				else
				{
					writer.Write(value);
				}
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00012708 File Offset: 0x00010908
		protected static void SpacePad(TextWriter writer, int length)
		{
			while (length >= 32)
			{
				writer.Write(PatternConverter.SPACES[5]);
				length -= 32;
			}
			for (int i = 4; i >= 0; i--)
			{
				if ((length & 1 << i) != 0)
				{
					writer.Write(PatternConverter.SPACES[i]);
				}
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001276E File Offset: 0x0001096E
		protected static void WriteDictionary(TextWriter writer, ILoggerRepository repository, IDictionary value)
		{
			PatternConverter.WriteDictionary(writer, repository, value.GetEnumerator());
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00012780 File Offset: 0x00010980
		protected static void WriteDictionary(TextWriter writer, ILoggerRepository repository, IDictionaryEnumerator value)
		{
			writer.Write("{");
			bool flag = true;
			while (value.MoveNext())
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					writer.Write(", ");
				}
				PatternConverter.WriteObject(writer, repository, value.Key);
				writer.Write("=");
				PatternConverter.WriteObject(writer, repository, value.Value);
			}
			writer.Write("}");
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x000127FC File Offset: 0x000109FC
		protected static void WriteObject(TextWriter writer, ILoggerRepository repository, object value)
		{
			if (repository != null)
			{
				repository.RendererMap.FindAndRender(value, writer);
			}
			else if (value == null)
			{
				writer.Write(SystemInfo.NullText);
			}
			else
			{
				writer.Write(value.ToString());
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00012850 File Offset: 0x00010A50
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00012868 File Offset: 0x00010A68
		public PropertiesDictionary Properties
		{
			get
			{
				return this.properties;
			}
			set
			{
				this.properties = value;
			}
		}

		// Token: 0x040001F0 RID: 496
		private const int c_renderBufferSize = 256;

		// Token: 0x040001F1 RID: 497
		private const int c_renderBufferMaxCapacity = 1024;

		// Token: 0x040001F2 RID: 498
		private static readonly string[] SPACES = new string[]
		{
			" ",
			"  ",
			"    ",
			"        ",
			"                ",
			"                                "
		};

		// Token: 0x040001F3 RID: 499
		private PatternConverter m_next;

		// Token: 0x040001F4 RID: 500
		private int m_min = -1;

		// Token: 0x040001F5 RID: 501
		private int m_max = int.MaxValue;

		// Token: 0x040001F6 RID: 502
		private bool m_leftAlign = false;

		// Token: 0x040001F7 RID: 503
		private string m_option = null;

		// Token: 0x040001F8 RID: 504
		private ReusableStringWriter m_formatWriter = new ReusableStringWriter(CultureInfo.InvariantCulture);

		// Token: 0x040001F9 RID: 505
		private PropertiesDictionary properties;
	}
}
