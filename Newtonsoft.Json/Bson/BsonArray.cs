using System;
using System.Collections;
using System.Collections.Generic;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000100 RID: 256
	internal class BsonArray : BsonToken, IEnumerable<BsonToken>, IEnumerable
	{
		// Token: 0x06000D7B RID: 3451 RVA: 0x0003682D File Offset: 0x00034A2D
		public void Add(BsonToken token)
		{
			this._children.Add(token);
			token.Parent = this;
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x00036842 File Offset: 0x00034A42
		public override BsonType Type
		{
			get
			{
				return BsonType.Array;
			}
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x00036845 File Offset: 0x00034A45
		public IEnumerator<BsonToken> GetEnumerator()
		{
			return this._children.GetEnumerator();
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00036857 File Offset: 0x00034A57
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000416 RID: 1046
		private readonly List<BsonToken> _children = new List<BsonToken>();
	}
}
