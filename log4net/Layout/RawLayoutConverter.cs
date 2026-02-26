using System;
using log4net.Util.TypeConverters;

namespace log4net.Layout
{
	// Token: 0x020000AD RID: 173
	public class RawLayoutConverter : IConvertFrom
	{
		// Token: 0x060004EA RID: 1258 RVA: 0x00013FB4 File Offset: 0x000121B4
		public bool CanConvertFrom(Type sourceType)
		{
			return typeof(ILayout).IsAssignableFrom(sourceType);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00013FD8 File Offset: 0x000121D8
		public object ConvertFrom(object source)
		{
			ILayout layout = source as ILayout;
			if (layout != null)
			{
				return new Layout2RawLayoutAdapter(layout);
			}
			throw ConversionNotSupportedException.Create(typeof(IRawLayout), source);
		}
	}
}
