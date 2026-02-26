using System;
using System.Text.RegularExpressions;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x02000085 RID: 133
	public class StringMatchFilter : FilterSkeleton
	{
		// Token: 0x0600045F RID: 1119 RVA: 0x00012200 File Offset: 0x00010400
		public override void ActivateOptions()
		{
			if (this.m_stringRegexToMatch != null)
			{
				this.m_regexToMatch = new Regex(this.m_stringRegexToMatch, RegexOptions.Compiled);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00012230 File Offset: 0x00010430
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00012248 File Offset: 0x00010448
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

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00012254 File Offset: 0x00010454
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x0001226C File Offset: 0x0001046C
		public string StringToMatch
		{
			get
			{
				return this.m_stringToMatch;
			}
			set
			{
				this.m_stringToMatch = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00012278 File Offset: 0x00010478
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00012290 File Offset: 0x00010490
		public string RegexToMatch
		{
			get
			{
				return this.m_stringRegexToMatch;
			}
			set
			{
				this.m_stringRegexToMatch = value;
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001229C File Offset: 0x0001049C
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			string renderedMessage = loggingEvent.RenderedMessage;
			FilterDecision result;
			if (renderedMessage == null || (this.m_stringToMatch == null && this.m_regexToMatch == null))
			{
				result = FilterDecision.Neutral;
			}
			else if (this.m_regexToMatch != null)
			{
				if (!this.m_regexToMatch.Match(renderedMessage).Success)
				{
					result = FilterDecision.Neutral;
				}
				else if (this.m_acceptOnMatch)
				{
					result = FilterDecision.Accept;
				}
				else
				{
					result = FilterDecision.Deny;
				}
			}
			else if (this.m_stringToMatch != null)
			{
				if (renderedMessage.IndexOf(this.m_stringToMatch) == -1)
				{
					result = FilterDecision.Neutral;
				}
				else if (this.m_acceptOnMatch)
				{
					result = FilterDecision.Accept;
				}
				else
				{
					result = FilterDecision.Deny;
				}
			}
			else
			{
				result = FilterDecision.Neutral;
			}
			return result;
		}

		// Token: 0x040001EB RID: 491
		protected bool m_acceptOnMatch = true;

		// Token: 0x040001EC RID: 492
		protected string m_stringToMatch;

		// Token: 0x040001ED RID: 493
		protected string m_stringRegexToMatch;

		// Token: 0x040001EE RID: 494
		protected Regex m_regexToMatch;
	}
}
