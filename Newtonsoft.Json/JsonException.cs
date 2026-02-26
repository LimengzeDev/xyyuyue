using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x02000018 RID: 24
	[Serializable]
	public class JsonException : Exception
	{
		// Token: 0x0600008A RID: 138 RVA: 0x00002F85 File Offset: 0x00001185
		public JsonException()
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002F8D File Offset: 0x0000118D
		public JsonException(string message) : base(message)
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002F96 File Offset: 0x00001196
		public JsonException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002FA0 File Offset: 0x000011A0
		public JsonException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002FAA File Offset: 0x000011AA
		internal static JsonException Create(IJsonLineInfo lineInfo, string path, string message)
		{
			message = JsonPosition.FormatMessage(lineInfo, path, message);
			return new JsonException(message);
		}
	}
}
