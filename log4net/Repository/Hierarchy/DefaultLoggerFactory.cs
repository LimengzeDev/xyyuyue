using System;
using log4net.Core;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000C3 RID: 195
	internal class DefaultLoggerFactory : ILoggerFactory
	{
		// Token: 0x06000586 RID: 1414 RVA: 0x0001616B File Offset: 0x0001436B
		internal DefaultLoggerFactory()
		{
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00016178 File Offset: 0x00014378
		public Logger CreateLogger(ILoggerRepository repository, string name)
		{
			Logger result;
			if (name == null)
			{
				result = new RootLogger(repository.LevelMap.LookupWithDefault(Level.Debug));
			}
			else
			{
				result = new DefaultLoggerFactory.LoggerImpl(name);
			}
			return result;
		}

		// Token: 0x020000C5 RID: 197
		internal sealed class LoggerImpl : Logger
		{
			// Token: 0x060005A3 RID: 1443 RVA: 0x00016976 File Offset: 0x00014B76
			internal LoggerImpl(string name) : base(name)
			{
			}
		}
	}
}
