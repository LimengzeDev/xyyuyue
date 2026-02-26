using System;
using System.Diagnostics;
using System.IO;
using System.Security;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000DE RID: 222
	internal sealed class ProcessIdPatternConverter : PatternConverter
	{
		// Token: 0x06000658 RID: 1624 RVA: 0x00019F64 File Offset: 0x00018164
		[SecuritySafeCritical]
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				writer.Write(Process.GetCurrentProcess().Id);
			}
			catch (SecurityException)
			{
				LogLog.Debug(ProcessIdPatternConverter.declaringType, "Security exception while trying to get current process id. Error Ignored.");
				writer.Write(SystemInfo.NotAvailableText);
			}
		}

		// Token: 0x0400028C RID: 652
		private static readonly Type declaringType = typeof(ProcessIdPatternConverter);
	}
}
