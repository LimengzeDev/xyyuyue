using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x02000103 RID: 259
	public sealed class NullSecurityContext : SecurityContext
	{
		// Token: 0x0600076E RID: 1902 RVA: 0x0001D906 File Offset: 0x0001BB06
		private NullSecurityContext()
		{
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x0001D914 File Offset: 0x0001BB14
		public override IDisposable Impersonate(object state)
		{
			return null;
		}

		// Token: 0x040002C7 RID: 711
		public static readonly NullSecurityContext Instance = new NullSecurityContext();
	}
}
