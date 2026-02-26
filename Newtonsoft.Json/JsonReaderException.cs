using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class JsonReaderException : JsonException
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00004C4E File Offset: 0x00002E4E
		public int LineNumber { get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00004C56 File Offset: 0x00002E56
		public int LinePosition { get; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00004C5E File Offset: 0x00002E5E
		public string Path { get; }

		// Token: 0x0600011F RID: 287 RVA: 0x00004C66 File Offset: 0x00002E66
		public JsonReaderException()
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00004C6E File Offset: 0x00002E6E
		public JsonReaderException(string message) : base(message)
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00004C77 File Offset: 0x00002E77
		public JsonReaderException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00004C81 File Offset: 0x00002E81
		public JsonReaderException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00004C8B File Offset: 0x00002E8B
		public JsonReaderException(string message, string path, int lineNumber, int linePosition, Exception innerException) : base(message, innerException)
		{
			this.Path = path;
			this.LineNumber = lineNumber;
			this.LinePosition = linePosition;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00004CAC File Offset: 0x00002EAC
		internal static JsonReaderException Create(JsonReader reader, string message)
		{
			return JsonReaderException.Create(reader, message, null);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00004CB6 File Offset: 0x00002EB6
		internal static JsonReaderException Create(JsonReader reader, string message, Exception ex)
		{
			return JsonReaderException.Create(reader as IJsonLineInfo, reader.Path, message, ex);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00004CCC File Offset: 0x00002ECC
		internal static JsonReaderException Create(IJsonLineInfo lineInfo, string path, string message, Exception ex)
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
			return new JsonReaderException(message, path, lineNumber, linePosition, ex);
		}
	}
}
