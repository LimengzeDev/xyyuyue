using System;
using Newtonsoft.Json;

namespace YuYue.Common
{
	// Token: 0x02000014 RID: 20
	public class JsonHelper
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00005EAC File Offset: 0x000040AC
		static JsonHelper()
		{
			JsonSerializerSettings setting = new JsonSerializerSettings();
			JsonConvert.DefaultSettings = delegate()
			{
				setting.DateFormatHandling = DateFormatHandling.MicrosoftDateFormat;
				setting.DateTimeZoneHandling = DateTimeZoneHandling.Local;
				setting.DateFormatString = "yyyy-MM-dd HH:mm:ss";
				return setting;
			};
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005ECE File Offset: 0x000040CE
		public static T DeserializeObject<T>(string json)
		{
			return JsonConvert.DeserializeObject<T>(json);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005ED6 File Offset: 0x000040D6
		public static string SerializeObject(object obj)
		{
			return JsonConvert.SerializeObject(obj);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005EDE File Offset: 0x000040DE
		public static T JsonToObject<T>(string jsonData)
		{
			return JsonConvert.DeserializeObject<T>(jsonData);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005EE6 File Offset: 0x000040E6
		public static object JsonToObject2<T>(string jsonData)
		{
			return JsonConvert.DeserializeObject(jsonData, typeof(T));
		}
	}
}
