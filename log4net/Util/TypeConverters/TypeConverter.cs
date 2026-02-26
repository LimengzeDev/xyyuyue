using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000EB RID: 235
	internal class TypeConverter : IConvertFrom
	{
		// Token: 0x06000689 RID: 1673 RVA: 0x0001AA88 File Offset: 0x00018C88
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001AAAC File Offset: 0x00018CAC
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return SystemInfo.GetTypeFromString(text, true, true);
			}
			throw ConversionNotSupportedException.Create(typeof(Type), source);
		}
	}
}
