using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x02000082 RID: 130
	public class LevelMatchFilter : FilterSkeleton
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00011F54 File Offset: 0x00010154
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00011F6C File Offset: 0x0001016C
		public bool AcceptOnMatch
		{
			get
			{
				return this.m_acceptOnMatch;
			}
			set
			{
				this.m_acceptOnMatch = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00011F78 File Offset: 0x00010178
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x00011F90 File Offset: 0x00010190
		public Level LevelToMatch
		{
			get
			{
				return this.m_levelToMatch;
			}
			set
			{
				this.m_levelToMatch = value;
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00011F9C File Offset: 0x0001019C
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			FilterDecision result;
			if (this.m_levelToMatch != null && this.m_levelToMatch == loggingEvent.Level)
			{
				result = (this.m_acceptOnMatch ? FilterDecision.Accept : FilterDecision.Deny);
			}
			else
			{
				result = FilterDecision.Neutral;
			}
			return result;
		}

		// Token: 0x040001E4 RID: 484
		private bool m_acceptOnMatch = true;

		// Token: 0x040001E5 RID: 485
		private Level m_levelToMatch;
	}
}
