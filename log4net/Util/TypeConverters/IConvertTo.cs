using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000E7 RID: 231
	public interface IConvertTo
	{
		// Token: 0x0600067B RID: 1659
		bool CanConvertTo(Type targetType);

		// Token: 0x0600067C RID: 1660
		object ConvertTo(object source, Type targetType);
	}
}
