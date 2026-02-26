using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000B9 RID: 185
	public class JRaw : JValue
	{
		// Token: 0x06000A8B RID: 2699 RVA: 0x0002AC24 File Offset: 0x00028E24
		public static async Task<JRaw> CreateAsync(JsonReader reader, CancellationToken cancellationToken = default(CancellationToken))
		{
			JRaw result;
			using (StringWriter sw = new StringWriter(CultureInfo.InvariantCulture))
			{
				using (JsonTextWriter jsonWriter = new JsonTextWriter(sw))
				{
					await jsonWriter.WriteTokenSyncReadingAsync(reader, cancellationToken).ConfigureAwait(false);
					result = new JRaw(sw.ToString());
				}
			}
			return result;
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x0002AC71 File Offset: 0x00028E71
		public JRaw(JRaw other) : base(other)
		{
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0002AC7A File Offset: 0x00028E7A
		public JRaw(object rawJson) : base(rawJson, JTokenType.Raw)
		{
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0002AC88 File Offset: 0x00028E88
		public static JRaw Create(JsonReader reader)
		{
			JRaw result;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				using (JsonTextWriter jsonTextWriter = new JsonTextWriter(stringWriter))
				{
					jsonTextWriter.WriteToken(reader);
					result = new JRaw(stringWriter.ToString());
				}
			}
			return result;
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0002ACF0 File Offset: 0x00028EF0
		internal override JToken CloneToken()
		{
			return new JRaw(this);
		}
	}
}
