using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000AC RID: 172
	public interface IConvertFrom
	{
		// Token: 0x060004E8 RID: 1256
		bool CanConvertFrom(Type sourceType);

		// Token: 0x060004E9 RID: 1257
		object ConvertFrom(object source);
	}
}
