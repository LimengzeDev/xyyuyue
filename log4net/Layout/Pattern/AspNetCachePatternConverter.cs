using System;
using System.IO;
using System.Web;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200008D RID: 141
	internal sealed class AspNetCachePatternConverter : AspNetPatternLayoutConverter
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x000129A8 File Offset: 0x00010BA8
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext)
		{
			if (HttpRuntime.Cache != null)
			{
				if (this.Option != null)
				{
					PatternConverter.WriteObject(writer, loggingEvent.Repository, HttpRuntime.Cache[this.Option]);
				}
				else
				{
					PatternConverter.WriteObject(writer, loggingEvent.Repository, HttpRuntime.Cache.GetEnumerator());
				}
			}
			else
			{
				writer.Write(SystemInfo.NotAvailableText);
			}
		}
	}
}
