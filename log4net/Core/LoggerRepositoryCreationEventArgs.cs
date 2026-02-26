using System;
using log4net.Repository;

namespace log4net.Core
{
	// Token: 0x02000061 RID: 97
	public class LoggerRepositoryCreationEventArgs : EventArgs
	{
		// Token: 0x06000303 RID: 771 RVA: 0x0000DCCE File Offset: 0x0000BECE
		public LoggerRepositoryCreationEventArgs(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000DCE0 File Offset: 0x0000BEE0
		public ILoggerRepository LoggerRepository
		{
			get
			{
				return this.m_repository;
			}
		}

		// Token: 0x0400016C RID: 364
		private ILoggerRepository m_repository;
	}
}
