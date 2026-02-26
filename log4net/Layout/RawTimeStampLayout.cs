using System;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000AF RID: 175
	public class RawTimeStampLayout : IRawLayout
	{
		// Token: 0x060004F2 RID: 1266 RVA: 0x00014074 File Offset: 0x00012274
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.TimeStamp;
		}
	}
}
