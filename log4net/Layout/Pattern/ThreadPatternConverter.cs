using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A1 RID: 161
	internal sealed class ThreadPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004B9 RID: 1209 RVA: 0x00013469 File Offset: 0x00011669
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.ThreadName);
		}
	}
}
