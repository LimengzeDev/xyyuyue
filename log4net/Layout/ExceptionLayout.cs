using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000A9 RID: 169
	public class ExceptionLayout : LayoutSkeleton
	{
		// Token: 0x060004E2 RID: 1250 RVA: 0x00013F24 File Offset: 0x00012124
		public ExceptionLayout()
		{
			this.IgnoresException = false;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00013F37 File Offset: 0x00012137
		public override void ActivateOptions()
		{
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00013F3C File Offset: 0x0001213C
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			writer.Write(loggingEvent.GetExceptionString());
		}
	}
}
