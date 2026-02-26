using System;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000074 RID: 116
	public class SecurityContextProvider
	{
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00011634 File Offset: 0x0000F834
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x0001164B File Offset: 0x0000F84B
		public static SecurityContextProvider DefaultProvider
		{
			get
			{
				return SecurityContextProvider.s_defaultProvider;
			}
			set
			{
				SecurityContextProvider.s_defaultProvider = value;
			}
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00011654 File Offset: 0x0000F854
		protected SecurityContextProvider()
		{
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00011660 File Offset: 0x0000F860
		public virtual SecurityContext CreateSecurityContext(object consumer)
		{
			return NullSecurityContext.Instance;
		}

		// Token: 0x040001C9 RID: 457
		private static SecurityContextProvider s_defaultProvider = new SecurityContextProvider();
	}
}
