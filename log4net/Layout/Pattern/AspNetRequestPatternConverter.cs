using System;
using System.IO;
using System.Web;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200008F RID: 143
	internal sealed class AspNetRequestPatternConverter : AspNetPatternLayoutConverter
	{
		// Token: 0x0600048B RID: 1163 RVA: 0x00012A80 File Offset: 0x00010C80
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext)
		{
			HttpRequest httpRequest = null;
			try
			{
				httpRequest = httpContext.Request;
			}
			catch (HttpException)
			{
			}
			if (httpRequest != null)
			{
				if (this.Option != null)
				{
					PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Request.Params[this.Option]);
				}
				else
				{
					PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Request.Params);
				}
			}
			else
			{
				writer.Write(SystemInfo.NotAvailableText);
			}
		}
	}
}
