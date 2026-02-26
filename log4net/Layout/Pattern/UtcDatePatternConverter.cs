using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A4 RID: 164
	internal class UtcDatePatternConverter : DatePatternConverter
	{
		// Token: 0x060004BF RID: 1215 RVA: 0x000134C4 File Offset: 0x000116C4
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			try
			{
				this.m_dateFormatter.FormatDate(loggingEvent.TimeStamp.ToUniversalTime(), writer);
			}
			catch (Exception exception)
			{
				LogLog.Error(UtcDatePatternConverter.declaringType, "Error occurred while converting date.", exception);
			}
		}

		// Token: 0x04000203 RID: 515
		private static readonly Type declaringType = typeof(UtcDatePatternConverter);
	}
}
