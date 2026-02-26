using System;
using System.Collections;
using System.Collections.Generic;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000FF RID: 255
	internal class BsonObject : BsonToken, IEnumerable<BsonProperty>, IEnumerable
	{
		// Token: 0x06000D76 RID: 3446 RVA: 0x000367D0 File Offset: 0x000349D0
		public void Add(string name, BsonToken token)
		{
			this._children.Add(new BsonProperty
			{
				Name = new BsonString(name, false),
				Value = token
			});
			token.Parent = this;
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x000367FD File Offset: 0x000349FD
		public override BsonType Type
		{
			get
			{
				return BsonType.Object;
			}
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00036800 File Offset: 0x00034A00
		public IEnumerator<BsonProperty> GetEnumerator()
		{
			return this._children.GetEnumerator();
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00036812 File Offset: 0x00034A12
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000415 RID: 1045
		private readonly List<BsonProperty> _children = new List<BsonProperty>();
	}
}
