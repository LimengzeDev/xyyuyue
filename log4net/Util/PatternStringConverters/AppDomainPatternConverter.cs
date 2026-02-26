using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000D7 RID: 215
	internal sealed class AppDomainPatternConverter : PatternConverter
	{
		// Token: 0x06000643 RID: 1603 RVA: 0x00019A7C File Offset: 0x00017C7C
		protected override void Convert(TextWriter writer, object state)
		{
			writer.Write(SystemInfo.ApplicationFriendlyName);
		}
	}
}
