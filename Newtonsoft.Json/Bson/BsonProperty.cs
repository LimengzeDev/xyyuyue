using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000107 RID: 263
	internal class BsonProperty
	{
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00036983 File Offset: 0x00034B83
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x0003698B File Offset: 0x00034B8B
		public BsonString Name { get; set; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x00036994 File Offset: 0x00034B94
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x0003699C File Offset: 0x00034B9C
		public BsonToken Value { get; set; }
	}
}
