using System;

namespace log4net.Core
{
	// Token: 0x0200006C RID: 108
	public abstract class LoggerWrapperImpl : ILoggerWrapper
	{
		// Token: 0x06000396 RID: 918 RVA: 0x0000FBF0 File Offset: 0x0000DDF0
		protected LoggerWrapperImpl(ILogger logger)
		{
			this.m_logger = logger;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000397 RID: 919 RVA: 0x0000FC04 File Offset: 0x0000DE04
		public virtual ILogger Logger
		{
			get
			{
				return this.m_logger;
			}
		}

		// Token: 0x04000198 RID: 408
		private readonly ILogger m_logger;
	}
}
