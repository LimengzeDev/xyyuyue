using System;
using System.Diagnostics;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x02000046 RID: 70
	public class TraceAppender : AppenderSkeleton
	{
		// Token: 0x06000264 RID: 612 RVA: 0x0000ACB4 File Offset: 0x00008EB4
		public TraceAppender()
		{
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000ACD6 File Offset: 0x00008ED6
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public TraceAppender(ILayout layout)
		{
			this.Layout = layout;
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000AD00 File Offset: 0x00008F00
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000AD18 File Offset: 0x00008F18
		public bool ImmediateFlush
		{
			get
			{
				return this.m_immediateFlush;
			}
			set
			{
				this.m_immediateFlush = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000AD24 File Offset: 0x00008F24
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000AD3C File Offset: 0x00008F3C
		public PatternLayout Category
		{
			get
			{
				return this.m_category;
			}
			set
			{
				this.m_category = value;
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000AD48 File Offset: 0x00008F48
		protected override void Append(LoggingEvent loggingEvent)
		{
			Trace.Write(base.RenderLoggingEvent(loggingEvent), this.m_category.Format(loggingEvent));
			if (this.m_immediateFlush)
			{
				Trace.Flush();
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000AD84 File Offset: 0x00008F84
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000140 RID: 320
		private bool m_immediateFlush = true;

		// Token: 0x04000141 RID: 321
		private PatternLayout m_category = new PatternLayout("%logger");
	}
}
