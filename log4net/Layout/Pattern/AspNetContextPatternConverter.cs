using System;
using System.IO;
using System.Web;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200008E RID: 142
	internal sealed class AspNetContextPatternConverter : AspNetPatternLayoutConverter
	{
		// Token: 0x06000489 RID: 1161 RVA: 0x00012A24 File Offset: 0x00010C24
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext)
		{
			if (this.Option != null)
			{
				PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Items[this.Option]);
			}
			else
			{
				PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Items);
			}
		}
	}
}
