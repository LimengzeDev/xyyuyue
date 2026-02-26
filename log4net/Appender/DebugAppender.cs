using System;
using System.Diagnostics;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x0200001D RID: 29
	public class DebugAppender : AppenderSkeleton
	{
		// Token: 0x060000FC RID: 252 RVA: 0x00005297 File Offset: 0x00003497
		public DebugAppender()
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000052A9 File Offset: 0x000034A9
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public DebugAppender(ILayout layout)
		{
			this.Layout = layout;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000FE RID: 254 RVA: 0x000052C4 File Offset: 0x000034C4
		// (set) Token: 0x060000FF RID: 255 RVA: 0x000052DC File Offset: 0x000034DC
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

		// Token: 0x06000100 RID: 256 RVA: 0x000052E8 File Offset: 0x000034E8
		protected override void Append(LoggingEvent loggingEvent)
		{
			Debug.Write(base.RenderLoggingEvent(loggingEvent), loggingEvent.LoggerName);
			if (this.m_immediateFlush)
			{
				Debug.Flush();
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00005320 File Offset: 0x00003520
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000075 RID: 117
		private bool m_immediateFlush = true;
	}
}
