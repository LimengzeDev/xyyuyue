using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000102 RID: 258
	internal class BsonValue : BsonToken
	{
		// Token: 0x06000D83 RID: 3459 RVA: 0x000368A2 File Offset: 0x00034AA2
		public BsonValue(object value, BsonType type)
		{
			this._value = value;
			this._type = type;
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x000368B8 File Offset: 0x00034AB8
		public object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x000368C0 File Offset: 0x00034AC0
		public override BsonType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x0400041A RID: 1050
		private readonly object _value;

		// Token: 0x0400041B RID: 1051
		private readonly BsonType _type;
	}
}
