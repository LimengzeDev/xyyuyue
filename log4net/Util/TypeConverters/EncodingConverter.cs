using System;
using System.Text;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000E6 RID: 230
	internal class EncodingConverter : IConvertFrom
	{
		// Token: 0x06000678 RID: 1656 RVA: 0x0001A7B0 File Offset: 0x000189B0
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0001A7D4 File Offset: 0x000189D4
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return Encoding.GetEncoding(text);
			}
			throw ConversionNotSupportedException.Create(typeof(Encoding), source);
		}
	}
}
