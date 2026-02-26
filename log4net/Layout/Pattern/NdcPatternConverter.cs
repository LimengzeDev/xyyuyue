using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200009C RID: 156
	internal sealed class NdcPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004AA RID: 1194 RVA: 0x000130FC File Offset: 0x000112FC
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.LookupProperty("NDC"));
		}
	}
}
