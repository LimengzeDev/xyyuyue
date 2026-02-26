using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000101 RID: 257
	internal class BsonEmpty : BsonToken
	{
		// Token: 0x06000D80 RID: 3456 RVA: 0x00036872 File Offset: 0x00034A72
		private BsonEmpty(BsonType type)
		{
			this.Type = type;
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x00036881 File Offset: 0x00034A81
		public override BsonType Type { get; }

		// Token: 0x04000417 RID: 1047
		public static readonly BsonToken Null = new BsonEmpty(BsonType.Null);

		// Token: 0x04000418 RID: 1048
		public static readonly BsonToken Undefined = new BsonEmpty(BsonType.Undefined);
	}
}
