using System;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.DateFormatter;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000091 RID: 145
	internal class DatePatternConverter : PatternLayoutConverter, IOptionHandler
	{
		// Token: 0x0600048F RID: 1167 RVA: 0x00012BA4 File Offset: 0x00010DA4
		public void ActivateOptions()
		{
			string text = this.Option;
			if (text == null)
			{
				text = "ISO8601";
			}
			if (string.Compare(text, "ISO8601", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new Iso8601DateFormatter();
			}
			else if (string.Compare(text, "ABSOLUTE", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new AbsoluteTimeDateFormatter();
			}
			else if (string.Compare(text, "DATE", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new DateTimeDateFormatter();
			}
			else
			{
				try
				{
					this.m_dateFormatter = new SimpleDateFormatter(text);
				}
				catch (Exception exception)
				{
					LogLog.Error(DatePatternConverter.declaringType, "Could not instantiate SimpleDateFormatter with [" + text + "]", exception);
					this.m_dateFormatter = new Iso8601DateFormatter();
				}
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00012C9C File Offset: 0x00010E9C
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			try
			{
				this.m_dateFormatter.FormatDate(loggingEvent.TimeStamp, writer);
			}
			catch (Exception exception)
			{
				LogLog.Error(DatePatternConverter.declaringType, "Error occurred while converting date.", exception);
			}
		}

		// Token: 0x040001FB RID: 507
		protected IDateFormatter m_dateFormatter;

		// Token: 0x040001FC RID: 508
		private static readonly Type declaringType = typeof(DatePatternConverter);
	}
}
