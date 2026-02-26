using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000FE RID: 254
	internal abstract class BsonToken
	{
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000D70 RID: 3440
		public abstract BsonType Type { get; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x000367A6 File Offset: 0x000349A6
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x000367AE File Offset: 0x000349AE
		public BsonToken Parent { get; set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x000367B7 File Offset: 0x000349B7
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x000367BF File Offset: 0x000349BF
		public int CalculatedSize { get; set; }
	}
}
