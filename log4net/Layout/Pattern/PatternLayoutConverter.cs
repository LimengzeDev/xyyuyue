using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200008A RID: 138
	public abstract class PatternLayoutConverter : PatternConverter
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x000128D0 File Offset: 0x00010AD0
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x000128E8 File Offset: 0x00010AE8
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

		// Token: 0x06000480 RID: 1152
		protected abstract void Convert(TextWriter writer, LoggingEvent loggingEvent);

		// Token: 0x06000481 RID: 1153 RVA: 0x000128F4 File Offset: 0x00010AF4
		protected override void Convert(TextWriter writer, object state)
		{
			LoggingEvent loggingEvent = state as LoggingEvent;
			if (loggingEvent != null)
			{
				this.Convert(writer, loggingEvent);
				return;
			}
			throw new ArgumentException("state must be of type [" + typeof(LoggingEvent).FullName + "]", "state");
		}

		// Token: 0x040001FA RID: 506
		private bool m_ignoresException = true;
	}
}
