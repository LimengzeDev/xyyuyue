using System;
using log4net.Layout;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000E9 RID: 233
	internal class PatternLayoutConverter : IConvertFrom
	{
		// Token: 0x06000681 RID: 1665 RVA: 0x0001A958 File Offset: 0x00018B58
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0001A97C File Offset: 0x00018B7C
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return new PatternLayout(text);
			}
			throw ConversionNotSupportedException.Create(typeof(PatternLayout), source);
		}
	}
}
