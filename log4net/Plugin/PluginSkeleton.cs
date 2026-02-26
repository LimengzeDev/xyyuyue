using System;
using log4net.Repository;

namespace log4net.Plugin
{
	// Token: 0x020000BF RID: 191
	public abstract class PluginSkeleton : IPlugin
	{
		// Token: 0x06000574 RID: 1396 RVA: 0x00015FA8 File Offset: 0x000141A8
		protected PluginSkeleton(string name)
		{
			this.m_name = name;
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00015FBC File Offset: 0x000141BC
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x00015FD4 File Offset: 0x000141D4
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00015FDE File Offset: 0x000141DE
		public virtual void Attach(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00015FE8 File Offset: 0x000141E8
		public virtual void Shutdown()
		{
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00015FEC File Offset: 0x000141EC
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00016004 File Offset: 0x00014204
		protected virtual ILoggerRepository LoggerRepository
		{
			get
			{
				return this.m_repository;
			}
			set
			{
				this.m_repository = value;
			}
		}

		// Token: 0x04000242 RID: 578
		private string m_name;

		// Token: 0x04000243 RID: 579
		private ILoggerRepository m_repository;
	}
}
