using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace log4net.Util
{
	// Token: 0x020000F1 RID: 241
	public abstract class TextWriterAdapter : TextWriter
	{
		// Token: 0x060006AA RID: 1706 RVA: 0x0001B288 File Offset: 0x00019488
		protected TextWriterAdapter(TextWriter writer) : base(CultureInfo.InvariantCulture)
		{
			this.m_writer = writer;
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0001B2A0 File Offset: 0x000194A0
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x0001B2B8 File Offset: 0x000194B8
		protected TextWriter Writer
		{
			get
			{
				return this.m_writer;
			}
			set
			{
				this.m_writer = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x0001B2C4 File Offset: 0x000194C4
		public override Encoding Encoding
		{
			get
			{
				return this.m_writer.Encoding;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0001B2E4 File Offset: 0x000194E4
		public override IFormatProvider FormatProvider
		{
			get
			{
				return this.m_writer.FormatProvider;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x0001B304 File Offset: 0x00019504
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x0001B321 File Offset: 0x00019521
		public override string NewLine
		{
			get
			{
				return this.m_writer.NewLine;
			}
			set
			{
				this.m_writer.NewLine = value;
			}
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0001B331 File Offset: 0x00019531
		public override void Close()
		{
			this.m_writer.Close();
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0001B340 File Offset: 0x00019540
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				((IDisposable)this.m_writer).Dispose();
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0001B364 File Offset: 0x00019564
		public override void Flush()
		{
			this.m_writer.Flush();
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0001B373 File Offset: 0x00019573
		public override void Write(char value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0001B383 File Offset: 0x00019583
		public override void Write(char[] buffer, int index, int count)
		{
			this.m_writer.Write(buffer, index, count);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0001B395 File Offset: 0x00019595
		public override void Write(string value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x0400029E RID: 670
		private TextWriter m_writer;
	}
}
