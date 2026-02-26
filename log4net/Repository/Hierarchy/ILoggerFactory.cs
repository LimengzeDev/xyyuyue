using System;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000C2 RID: 194
	public interface ILoggerFactory
	{
		// Token: 0x06000585 RID: 1413
		Logger CreateLogger(ILoggerRepository repository, string name);
	}
}
