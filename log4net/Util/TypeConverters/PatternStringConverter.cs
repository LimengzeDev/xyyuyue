using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000EA RID: 234
	internal class PatternStringConverter : IConvertTo, IConvertFrom
	{
		// Token: 0x06000684 RID: 1668 RVA: 0x0001A9C0 File Offset: 0x00018BC0
		public bool CanConvertTo(Type targetType)
		{
			return typeof(string).IsAssignableFrom(targetType);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001A9E4 File Offset: 0x00018BE4
		public object ConvertTo(object source, Type targetType)
		{
			PatternString patternString = source as PatternString;
			if (patternString != null && this.CanConvertTo(targetType))
			{
				return patternString.Format();
			}
			throw ConversionNotSupportedException.Create(targetType, source);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001AA20 File Offset: 0x00018C20
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001AA44 File Offset: 0x00018C44
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return new PatternString(text);
			}
			throw ConversionNotSupportedException.Create(typeof(PatternString), source);
		}
	}
}
