using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000029 RID: 41
	public enum JsonToken
	{
		// Token: 0x040000E8 RID: 232
		None,
		// Token: 0x040000E9 RID: 233
		StartObject,
		// Token: 0x040000EA RID: 234
		StartArray,
		// Token: 0x040000EB RID: 235
		StartConstructor,
		// Token: 0x040000EC RID: 236
		PropertyName,
		// Token: 0x040000ED RID: 237
		Comment,
		// Token: 0x040000EE RID: 238
		Raw,
		// Token: 0x040000EF RID: 239
		Integer,
		// Token: 0x040000F0 RID: 240
		Float,
		// Token: 0x040000F1 RID: 241
		String,
		// Token: 0x040000F2 RID: 242
		Boolean,
		// Token: 0x040000F3 RID: 243
		Null,
		// Token: 0x040000F4 RID: 244
		Undefined,
		// Token: 0x040000F5 RID: 245
		EndObject,
		// Token: 0x040000F6 RID: 246
		EndArray,
		// Token: 0x040000F7 RID: 247
		EndConstructor,
		// Token: 0x040000F8 RID: 248
		Date,
		// Token: 0x040000F9 RID: 249
		Bytes
	}
}
