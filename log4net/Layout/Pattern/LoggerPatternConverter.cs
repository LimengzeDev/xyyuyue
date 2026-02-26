using System;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000099 RID: 153
	internal sealed class LoggerPatternConverter : NamedPatternConverter
	{
		// Token: 0x060004A4 RID: 1188 RVA: 0x000130AC File Offset: 0x000112AC
		protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
		{
			return loggingEvent.LoggerName;
		}
	}
}
