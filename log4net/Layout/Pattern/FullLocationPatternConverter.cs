using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000094 RID: 148
	internal sealed class FullLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000497 RID: 1175 RVA: 0x00012E77 File Offset: 0x00011077
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.FullInfo);
		}
	}
}
