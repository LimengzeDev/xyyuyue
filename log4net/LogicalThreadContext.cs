using System;
using log4net.Util;

namespace log4net
{
	// Token: 0x0200011C RID: 284
	public sealed class LogicalThreadContext
	{
		// Token: 0x06000836 RID: 2102 RVA: 0x000208DD File Offset: 0x0001EADD
		private LogicalThreadContext()
		{
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x000208E8 File Offset: 0x0001EAE8
		public static LogicalThreadContextProperties Properties
		{
			get
			{
				return LogicalThreadContext.s_properties;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x00020900 File Offset: 0x0001EB00
		public static ThreadContextStacks Stacks
		{
			get
			{
				return LogicalThreadContext.s_stacks;
			}
		}

		// Token: 0x0400030A RID: 778
		private static readonly LogicalThreadContextProperties s_properties = new LogicalThreadContextProperties();

		// Token: 0x0400030B RID: 779
		private static readonly ThreadContextStacks s_stacks = new ThreadContextStacks(LogicalThreadContext.s_properties);
	}
}
