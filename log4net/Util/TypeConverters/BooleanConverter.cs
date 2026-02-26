using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000E3 RID: 227
	internal class BooleanConverter : IConvertFrom
	{
		// Token: 0x06000667 RID: 1639 RVA: 0x0001A2E4 File Offset: 0x000184E4
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0001A308 File Offset: 0x00018508
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return bool.Parse(text);
			}
			throw ConversionNotSupportedException.Create(typeof(bool), source);
		}
	}
}
