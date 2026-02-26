using System;

namespace log4net.Core
{
	// Token: 0x02000068 RID: 104
	public class LevelEvaluator : ITriggeringEventEvaluator
	{
		// Token: 0x06000360 RID: 864 RVA: 0x0000ECD4 File Offset: 0x0000CED4
		public LevelEvaluator() : this(Level.Off)
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000ECE4 File Offset: 0x0000CEE4
		public LevelEvaluator(Level threshold)
		{
			if (threshold == null)
			{
				throw new ArgumentNullException("threshold");
			}
			this.m_threshold = threshold;
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000362 RID: 866 RVA: 0x0000ED1C File Offset: 0x0000CF1C
		// (set) Token: 0x06000363 RID: 867 RVA: 0x0000ED34 File Offset: 0x0000CF34
		public Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				this.m_threshold = value;
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000ED40 File Offset: 0x0000CF40
		public bool IsTriggeringEvent(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			return loggingEvent.Level >= this.m_threshold;
		}

		// Token: 0x0400018C RID: 396
		private Level m_threshold;
	}
}
