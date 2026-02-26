using System;
using log4net.Util;

namespace log4net
{
	// Token: 0x0200011A RID: 282
	public sealed class GlobalContext
	{
		// Token: 0x06000830 RID: 2096 RVA: 0x0002082D File Offset: 0x0001EA2D
		private GlobalContext()
		{
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00020838 File Offset: 0x0001EA38
		static GlobalContext()
		{
			GlobalContext.Properties["log4net:HostName"] = SystemInfo.HostName;
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x0002085C File Offset: 0x0001EA5C
		public static GlobalContextProperties Properties
		{
			get
			{
				return GlobalContext.s_properties;
			}
		}

		// Token: 0x04000305 RID: 773
		private static readonly GlobalContextProperties s_properties = new GlobalContextProperties();
	}
}
