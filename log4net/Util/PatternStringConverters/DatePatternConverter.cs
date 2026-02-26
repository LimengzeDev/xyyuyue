using System;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.DateFormatter;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000D8 RID: 216
	internal class DatePatternConverter : PatternConverter, IOptionHandler
	{
		// Token: 0x06000645 RID: 1605 RVA: 0x00019A94 File Offset: 0x00017C94
		public void ActivateOptions()
		{
			string text = this.Option;
			if (text == null)
			{
				text = "ISO8601";
			}
			if (string.Compare(text, "ISO8601", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new Iso8601DateFormatter();
			}
			else if (string.Compare(text, "ABSOLUTE", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new AbsoluteTimeDateFormatter();
			}
			else if (string.Compare(text, "DATE", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new DateTimeDateFormatter();
			}
			else
			{
				try
				{
					this.m_dateFormatter = new SimpleDateFormatter(text);
				}
				catch (Exception exception)
				{
					LogLog.Error(DatePatternConverter.declaringType, "Could not instantiate SimpleDateFormatter with [" + text + "]", exception);
					this.m_dateFormatter = new Iso8601DateFormatter();
				}
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00019B8C File Offset: 0x00017D8C
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				this.m_dateFormatter.FormatDate(DateTime.Now, writer);
			}
			catch (Exception exception)
			{
				LogLog.Error(DatePatternConverter.declaringType, "Error occurred while converting date.", exception);
			}
		}

		// Token: 0x04000287 RID: 647
		protected IDateFormatter m_dateFormatter;

		// Token: 0x04000288 RID: 648
		private static readonly Type declaringType = typeof(DatePatternConverter);
	}
}
