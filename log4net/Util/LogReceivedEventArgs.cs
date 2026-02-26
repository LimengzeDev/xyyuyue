using System;

namespace log4net.Util
{
	// Token: 0x020000FF RID: 255
	public class LogReceivedEventArgs : EventArgs
	{
		// Token: 0x06000755 RID: 1877 RVA: 0x0001D69B File Offset: 0x0001B89B
		public LogReceivedEventArgs(LogLog loglog)
		{
			this.loglog = loglog;
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x0001D6B0 File Offset: 0x0001B8B0
		public LogLog LogLog
		{
			get
			{
				return this.loglog;
			}
		}

		// Token: 0x040002C2 RID: 706
		private readonly LogLog loglog;
	}
}
