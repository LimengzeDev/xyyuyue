using System;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000B0 RID: 176
	public class RawUtcTimeStampLayout : IRawLayout
	{
		// Token: 0x060004F4 RID: 1268 RVA: 0x0001409C File Offset: 0x0001229C
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.TimeStamp.ToUniversalTime();
		}
	}
}
