using System;
using System.IO;
using System.Security;
using System.Threading;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000DB RID: 219
	internal sealed class IdentityPatternConverter : PatternConverter
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x00019DD0 File Offset: 0x00017FD0
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && Thread.CurrentPrincipal.Identity.Name != null)
				{
					writer.Write(Thread.CurrentPrincipal.Identity.Name);
				}
			}
			catch (SecurityException)
			{
				LogLog.Debug(IdentityPatternConverter.declaringType, "Security exception while trying to get current thread principal. Error Ignored.");
				writer.Write(SystemInfo.NotAvailableText);
			}
		}

		// Token: 0x0400028B RID: 651
		private static readonly Type declaringType = typeof(IdentityPatternConverter);
	}
}
