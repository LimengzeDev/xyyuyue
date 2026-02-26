using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000058 RID: 88
	internal static class JsonTokenUtils
	{
		// Token: 0x0600054C RID: 1356 RVA: 0x00017705 File Offset: 0x00015905
		internal static bool IsEndToken(JsonToken token)
		{
			return token - JsonToken.EndObject <= 2;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00017711 File Offset: 0x00015911
		internal static bool IsStartToken(JsonToken token)
		{
			return token - JsonToken.StartObject <= 2;
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001771C File Offset: 0x0001591C
		internal static bool IsPrimitiveToken(JsonToken token)
		{
			return token - JsonToken.Integer <= 5 || token - JsonToken.Date <= 1;
		}
	}
}
