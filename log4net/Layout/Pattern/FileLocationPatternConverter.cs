using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000093 RID: 147
	internal sealed class FileLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000495 RID: 1173 RVA: 0x00012E5A File Offset: 0x0001105A
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.FileName);
		}
	}
}
