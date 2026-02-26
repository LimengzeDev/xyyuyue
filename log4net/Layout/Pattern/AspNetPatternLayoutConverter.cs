using System;
using System.IO;
using System.Web;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200008C RID: 140
	internal abstract class AspNetPatternLayoutConverter : PatternLayoutConverter
	{
		// Token: 0x06000484 RID: 1156 RVA: 0x00012960 File Offset: 0x00010B60
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (HttpContext.Current == null)
			{
				writer.Write(SystemInfo.NotAvailableText);
			}
			else
			{
				this.Convert(writer, loggingEvent, HttpContext.Current);
			}
		}

		// Token: 0x06000485 RID: 1157
		protected abstract void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext);
	}
}
