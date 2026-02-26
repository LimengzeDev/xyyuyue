using System;
using System.IO;
using System.Security;
using System.Security.Principal;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000E1 RID: 225
	internal sealed class UserNamePatternConverter : PatternConverter
	{
		// Token: 0x06000661 RID: 1633 RVA: 0x0001A1F0 File Offset: 0x000183F0
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				WindowsIdentity current = WindowsIdentity.GetCurrent();
				if (current != null && current.Name != null)
				{
					writer.Write(current.Name);
				}
			}
			catch (SecurityException)
			{
				LogLog.Debug(UserNamePatternConverter.declaringType, "Security exception while trying to get current windows identity. Error Ignored.");
				writer.Write(SystemInfo.NotAvailableText);
			}
		}

		// Token: 0x04000290 RID: 656
		private static readonly Type declaringType = typeof(UserNamePatternConverter);
	}
}
