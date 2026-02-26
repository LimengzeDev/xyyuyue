using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000095 RID: 149
	internal sealed class IdentityPatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x00012E94 File Offset: 0x00011094
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Identity);
		}
	}
}
