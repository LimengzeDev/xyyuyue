using System;
using log4net.Core;
using log4net.Util.TypeConverters;

namespace log4net.Layout
{
	// Token: 0x020000AA RID: 170
	[TypeConverter(typeof(RawLayoutConverter))]
	public interface IRawLayout
	{
		// Token: 0x060004E5 RID: 1253
		object Format(LoggingEvent loggingEvent);
	}
}
