using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000E2 RID: 226
	internal class UtcDatePatternConverter : DatePatternConverter
	{
		// Token: 0x06000664 RID: 1636 RVA: 0x0001A27C File Offset: 0x0001847C
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				this.m_dateFormatter.FormatDate(DateTime.UtcNow, writer);
			}
			catch (Exception exception)
			{
				LogLog.Error(UtcDatePatternConverter.declaringType, "Error occurred while converting date.", exception);
			}
		}

		// Token: 0x04000291 RID: 657
		private static readonly Type declaringType = typeof(UtcDatePatternConverter);
	}
}
