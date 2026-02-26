using System;
using System.Web;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x02000013 RID: 19
	public class AspNetTraceAppender : AppenderSkeleton
	{
		// Token: 0x060000CD RID: 205 RVA: 0x00004A68 File Offset: 0x00002C68
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (HttpContext.Current != null)
			{
				if (HttpContext.Current.Trace.IsEnabled)
				{
					if (loggingEvent.Level >= Level.Warn)
					{
						HttpContext.Current.Trace.Warn(this.m_category.Format(loggingEvent), base.RenderLoggingEvent(loggingEvent));
					}
					else
					{
						HttpContext.Current.Trace.Write(this.m_category.Format(loggingEvent), base.RenderLoggingEvent(loggingEvent));
					}
				}
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00004B00 File Offset: 0x00002D00
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004B14 File Offset: 0x00002D14
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00004B2C File Offset: 0x00002D2C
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

		// Token: 0x04000051 RID: 81
		private PatternLayout m_category = new PatternLayout("%logger");
	}
}
