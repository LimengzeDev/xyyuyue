using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000104 RID: 260
	internal class BsonString : BsonValue
	{
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x000368EF File Offset: 0x00034AEF
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x000368F7 File Offset: 0x00034AF7
		public int ByteCount { get; set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00036900 File Offset: 0x00034B00
		public bool IncludeLength { get; }

		// Token: 0x06000D8B RID: 3467 RVA: 0x00036908 File Offset: 0x00034B08
		public BsonString(object value, bool includeLength) : base(value, BsonType.String)
		{
			this.IncludeLength = includeLength;
		}
	}
}
