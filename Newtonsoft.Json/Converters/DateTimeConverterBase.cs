using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000DA RID: 218
	public abstract class DateTimeConverterBase : JsonConverter
	{
		// Token: 0x06000C2A RID: 3114 RVA: 0x0003140C File Offset: 0x0002F60C
		public override bool CanConvert(Type objectType)
		{
			return objectType == typeof(DateTime) || objectType == typeof(DateTime?) || (objectType == typeof(DateTimeOffset) || objectType == typeof(DateTimeOffset?));
		}
	}
}
