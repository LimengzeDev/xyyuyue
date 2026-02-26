using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000D7 RID: 215
	public abstract class CustomCreationConverter<T> : JsonConverter
	{
		// Token: 0x06000C1A RID: 3098 RVA: 0x00030DF5 File Offset: 0x0002EFF5
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw new NotSupportedException("CustomCreationConverter should only be used while deserializing.");
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x00030E04 File Offset: 0x0002F004
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null)
			{
				return null;
			}
			T t = this.Create(objectType);
			if (t == null)
			{
				throw new JsonSerializationException("No object created.");
			}
			serializer.Populate(reader, t);
			return t;
		}

		// Token: 0x06000C1C RID: 3100
		public abstract T Create(Type objectType);

		// Token: 0x06000C1D RID: 3101 RVA: 0x00030E4C File Offset: 0x0002F04C
		public override bool CanConvert(Type objectType)
		{
			return typeof(T).IsAssignableFrom(objectType);
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000C1E RID: 3102 RVA: 0x00030E5E File Offset: 0x0002F05E
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}
	}
}
