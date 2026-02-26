using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200008B RID: 139
	internal sealed class AppDomainPatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000482 RID: 1154 RVA: 0x00012948 File Offset: 0x00010B48
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Domain);
		}
	}
}
