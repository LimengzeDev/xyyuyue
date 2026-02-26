using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000096 RID: 150
	internal sealed class LevelPatternConverter : PatternLayoutConverter
	{
		// Token: 0x0600049B RID: 1179 RVA: 0x00012EAC File Offset: 0x000110AC
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Level.DisplayName);
		}
	}
}
