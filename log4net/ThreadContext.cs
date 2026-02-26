using System;
using log4net.Util;

namespace log4net
{
	// Token: 0x02000120 RID: 288
	public sealed class ThreadContext
	{
		// Token: 0x0600086F RID: 2159 RVA: 0x00020ED0 File Offset: 0x0001F0D0
		private ThreadContext()
		{
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x00020EDC File Offset: 0x0001F0DC
		public static ThreadContextProperties Properties
		{
			get
			{
				return ThreadContext.s_properties;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00020EF4 File Offset: 0x0001F0F4
		public static ThreadContextStacks Stacks
		{
			get
			{
				return ThreadContext.s_stacks;
			}
		}

		// Token: 0x0400030D RID: 781
		private static readonly ThreadContextProperties s_properties = new ThreadContextProperties();

		// Token: 0x0400030E RID: 782
		private static readonly ThreadContextStacks s_stacks = new ThreadContextStacks(ThreadContext.s_properties);
	}
}
