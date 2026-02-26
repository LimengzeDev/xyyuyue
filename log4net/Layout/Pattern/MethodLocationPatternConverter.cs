using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200009B RID: 155
	internal sealed class MethodLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004A8 RID: 1192 RVA: 0x000130DF File Offset: 0x000112DF
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.MethodName);
		}
	}
}
