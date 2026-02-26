using System;

namespace log4net.Core
{
	// Token: 0x02000076 RID: 118
	public class TimeEvaluator : ITriggeringEventEvaluator
	{
		// Token: 0x06000426 RID: 1062 RVA: 0x00011855 File Offset: 0x0000FA55
		public TimeEvaluator() : this(0)
		{
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00011861 File Offset: 0x0000FA61
		public TimeEvaluator(int interval)
		{
			this.m_interval = interval;
			this.m_lasttime = DateTime.Now;
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00011880 File Offset: 0x0000FA80
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x00011898 File Offset: 0x0000FA98
		public int Interval
		{
			get
			{
				return this.m_interval;
			}
			set
			{
				this.m_interval = value;
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x000118A4 File Offset: 0x0000FAA4
		public bool IsTriggeringEvent(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			bool result;
			if (this.m_interval == 0)
			{
				result = false;
			}
			else
			{
				lock (this)
				{
					if (DateTime.Now.Subtract(this.m_lasttime).TotalSeconds > (double)this.m_interval)
					{
						this.m_lasttime = DateTime.Now;
						result = true;
					}
					else
					{
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x040001D1 RID: 465
		private const int DEFAULT_INTERVAL = 0;

		// Token: 0x040001D2 RID: 466
		private int m_interval;

		// Token: 0x040001D3 RID: 467
		private DateTime m_lasttime;
	}
}
