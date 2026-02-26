using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x020000A1 RID: 161
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	[Serializable]
	public class JsonSchemaException : JsonException
	{
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0002603F File Offset: 0x0002423F
		public int LineNumber { get; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00026047 File Offset: 0x00024247
		public int LinePosition { get; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x0002604F File Offset: 0x0002424F
		public string Path { get; }

		// Token: 0x060008DB RID: 2267 RVA: 0x00026057 File Offset: 0x00024257
		public JsonSchemaException()
		{
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0002605F File Offset: 0x0002425F
		public JsonSchemaException(string message) : base(message)
		{
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00026068 File Offset: 0x00024268
		public JsonSchemaException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00026072 File Offset: 0x00024272
		public JsonSchemaException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0002607C File Offset: 0x0002427C
		internal JsonSchemaException(string message, Exception innerException, string path, int lineNumber, int linePosition) : base(message, innerException)
		{
			this.Path = path;
			this.LineNumber = lineNumber;
			this.LinePosition = linePosition;
		}
	}
}
