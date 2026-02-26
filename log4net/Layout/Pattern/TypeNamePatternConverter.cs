using System;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A2 RID: 162
	internal sealed class TypeNamePatternConverter : NamedPatternConverter
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x00013484 File Offset: 0x00011684
		protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
		{
			return loggingEvent.LocationInformation.ClassName;
		}
	}
}
