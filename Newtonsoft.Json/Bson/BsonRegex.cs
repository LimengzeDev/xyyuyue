using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000106 RID: 262
	internal class BsonRegex : BsonToken
	{
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x0003693B File Offset: 0x00034B3B
		// (set) Token: 0x06000D90 RID: 3472 RVA: 0x00036943 File Offset: 0x00034B43
		public BsonString Pattern { get; set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x0003694C File Offset: 0x00034B4C
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x00036954 File Offset: 0x00034B54
		public BsonString Options { get; set; }

		// Token: 0x06000D93 RID: 3475 RVA: 0x0003695D File Offset: 0x00034B5D
		public BsonRegex(string pattern, string options)
		{
			this.Pattern = new BsonString(pattern, false);
			this.Options = new BsonString(options, false);
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0003697F File Offset: 0x00034B7F
		public override BsonType Type
		{
			get
			{
				return BsonType.Regex;
			}
		}
	}
}
