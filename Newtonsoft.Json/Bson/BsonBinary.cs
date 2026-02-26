using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000105 RID: 261
	internal class BsonBinary : BsonValue
	{
		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x00036919 File Offset: 0x00034B19
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x00036921 File Offset: 0x00034B21
		public BsonBinaryType BinaryType { get; set; }

		// Token: 0x06000D8E RID: 3470 RVA: 0x0003692A File Offset: 0x00034B2A
		public BsonBinary(byte[] value, BsonBinaryType binaryType) : base(value, BsonType.Binary)
		{
			this.BinaryType = binaryType;
		}
	}
}
