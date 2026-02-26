using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A3 RID: 163
	internal sealed class UserNamePatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x000134A9 File Offset: 0x000116A9
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.UserName);
		}
	}
}
