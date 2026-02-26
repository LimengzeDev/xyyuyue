using System;
using System.Globalization;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200009E RID: 158
	internal sealed class RelativeTimePatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004AE RID: 1198 RVA: 0x00013178 File Offset: 0x00011378
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(RelativeTimePatternConverter.TimeDifferenceInMillis(LoggingEvent.StartTime, loggingEvent.TimeStamp).ToString(NumberFormatInfo.InvariantInfo));
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000131AC File Offset: 0x000113AC
		private static long TimeDifferenceInMillis(DateTime start, DateTime end)
		{
			return (long)(end.ToUniversalTime() - start.ToUniversalTime()).TotalMilliseconds;
		}
	}
}
