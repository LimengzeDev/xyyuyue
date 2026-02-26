using System;
using log4net.Repository;

namespace log4net.Plugin
{
	// Token: 0x020000B8 RID: 184
	public interface IPlugin
	{
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000522 RID: 1314
		string Name { get; }

		// Token: 0x06000523 RID: 1315
		void Attach(ILoggerRepository repository);

		// Token: 0x06000524 RID: 1316
		void Shutdown();
	}
}
