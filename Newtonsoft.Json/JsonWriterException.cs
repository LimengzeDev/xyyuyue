using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x0200002C RID: 44
	[Serializable]
	public class JsonWriterException : JsonException
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00010489 File Offset: 0x0000E689
		public string Path { get; }

		// Token: 0x06000408 RID: 1032 RVA: 0x00010491 File Offset: 0x0000E691
		public JsonWriterException()
		{
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00010499 File Offset: 0x0000E699
		public JsonWriterException(string message) : base(message)
		{
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x000104A2 File Offset: 0x0000E6A2
		public JsonWriterException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x000104AC File Offset: 0x0000E6AC
		public JsonWriterException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000104B6 File Offset: 0x0000E6B6
		public JsonWriterException(string message, string path, Exception innerException) : base(message, innerException)
		{
			this.Path = path;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000104C7 File Offset: 0x0000E6C7
		internal static JsonWriterException Create(JsonWriter writer, string message, Exception ex)
		{
			return JsonWriterException.Create(writer.ContainerPath, message, ex);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000104D6 File Offset: 0x0000E6D6
		internal static JsonWriterException Create(string path, string message, Exception ex)
		{
			message = JsonPosition.FormatMessage(null, path, message);
			return new JsonWriterException(message, path, ex);
		}
	}
}
