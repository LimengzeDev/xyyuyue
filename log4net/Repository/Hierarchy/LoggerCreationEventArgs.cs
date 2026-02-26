using System;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000C7 RID: 199
	public class LoggerCreationEventArgs : EventArgs
	{
		// Token: 0x060005A8 RID: 1448 RVA: 0x00016982 File Offset: 0x00014B82
		public LoggerCreationEventArgs(Logger log)
		{
			this.m_log = log;
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00016994 File Offset: 0x00014B94
		public Logger Logger
		{
			get
			{
				return this.m_log;
			}
		}

		// Token: 0x04000250 RID: 592
		private Logger m_log;
	}
}
