using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class JsonSerializationException : JsonException
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00004D14 File Offset: 0x00002F14
		public int LineNumber { get; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00004D1C File Offset: 0x00002F1C
		public int LinePosition { get; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00004D24 File Offset: 0x00002F24
		public string Path { get; }

		// Token: 0x0600012B RID: 299 RVA: 0x00004D2C File Offset: 0x00002F2C
		public JsonSerializationException()
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00004D34 File Offset: 0x00002F34
		public JsonSerializationException(string message) : base(message)
		{
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00004D3D File Offset: 0x00002F3D
		public JsonSerializationException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00004D47 File Offset: 0x00002F47
		public JsonSerializationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00004D51 File Offset: 0x00002F51
		public JsonSerializationException(string message, string path, int lineNumber, int linePosition, Exception innerException) : base(message, innerException)
		{
			this.Path = path;
			this.LineNumber = lineNumber;
			this.LinePosition = linePosition;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00004D72 File Offset: 0x00002F72
		internal static JsonSerializationException Create(JsonReader reader, string message)
		{
			return JsonSerializationException.Create(reader, message, null);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00004D7C File Offset: 0x00002F7C
		internal static JsonSerializationException Create(JsonReader reader, string message, Exception ex)
		{
			return JsonSerializationException.Create(reader as IJsonLineInfo, reader.Path, message, ex);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00004D94 File Offset: 0x00002F94
		internal static JsonSerializationException Create(IJsonLineInfo lineInfo, string path, string message, Exception ex)
		{
			message = JsonPosition.FormatMessage(lineInfo, path, message);
			int lineNumber;
			int linePosition;
			if (lineInfo != null && lineInfo.HasLineInfo())
			{
				lineNumber = lineInfo.LineNumber;
				linePosition = lineInfo.LinePosition;
			}
			else
			{
				lineNumber = 0;
				linePosition = 0;
			}
			return new JsonSerializationException(message, path, lineNumber, linePosition, ex);
		}
	}
}
