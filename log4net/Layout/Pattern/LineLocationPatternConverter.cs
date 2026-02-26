using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000097 RID: 151
	internal sealed class LineLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x0600049D RID: 1181 RVA: 0x00012EC9 File Offset: 0x000110C9
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.LineNumber);
		}
	}
}
