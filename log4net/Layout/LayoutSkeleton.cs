using System;
using System.Globalization;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000A6 RID: 166
	public abstract class LayoutSkeleton : ILayout, IOptionHandler
	{
		// Token: 0x060004C8 RID: 1224
		public abstract void ActivateOptions();

		// Token: 0x060004C9 RID: 1225
		public abstract void Format(TextWriter writer, LoggingEvent loggingEvent);

		// Token: 0x060004CA RID: 1226 RVA: 0x00013554 File Offset: 0x00011754
		public string Format(LoggingEvent loggingEvent)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.Format(stringWriter, loggingEvent);
			return stringWriter.ToString();
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x00013580 File Offset: 0x00011780
		public virtual string ContentType
		{
			get
			{
				return "text/plain";
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00013598 File Offset: 0x00011798
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x000135B0 File Offset: 0x000117B0
		public virtual string Header
		{
			get
			{
				return this.m_header;
			}
			set
			{
				this.m_header = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x000135BC File Offset: 0x000117BC
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x000135D4 File Offset: 0x000117D4
		public virtual string Footer
		{
			get
			{
				return this.m_footer;
			}
			set
			{
				this.m_footer = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x000135E0 File Offset: 0x000117E0
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x000135F8 File Offset: 0x000117F8
		public virtual bool IgnoresException
		{
			get
			{
				return this.m_ignoresException;
			}
			set
			{
				this.m_ignoresException = value;
			}
		}

		// Token: 0x04000204 RID: 516
		private string m_header = null;

		// Token: 0x04000205 RID: 517
		private string m_footer = null;

		// Token: 0x04000206 RID: 518
		private bool m_ignoresException = true;
	}
}
