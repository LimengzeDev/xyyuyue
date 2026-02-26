using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000103 RID: 259
	internal class BsonBoolean : BsonValue
	{
		// Token: 0x06000D86 RID: 3462 RVA: 0x000368C8 File Offset: 0x00034AC8
		private BsonBoolean(bool value) : base(value, BsonType.Boolean)
		{
		}

		// Token: 0x0400041C RID: 1052
		public static readonly BsonBoolean False = new BsonBoolean(false);

		// Token: 0x0400041D RID: 1053
		public static readonly BsonBoolean True = new BsonBoolean(true);
	}
}
