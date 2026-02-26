using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200009A RID: 154
	internal sealed class MessagePatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004A6 RID: 1190 RVA: 0x000130CC File Offset: 0x000112CC
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			loggingEvent.WriteRenderedMessage(writer);
		}
	}
}
