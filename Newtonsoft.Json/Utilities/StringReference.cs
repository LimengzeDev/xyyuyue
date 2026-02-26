using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000063 RID: 99
	internal readonly struct StringReference
	{
		// Token: 0x170000CE RID: 206
		public char this[int i]
		{
			get
			{
				return this._chars[i];
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x000192EF File Offset: 0x000174EF
		public char[] Chars
		{
			get
			{
				return this._chars;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x000192F7 File Offset: 0x000174F7
		public int StartIndex
		{
			get
			{
				return this._startIndex;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x000192FF File Offset: 0x000174FF
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00019307 File Offset: 0x00017507
		public StringReference(char[] chars, int startIndex, int length)
		{
			this._chars = chars;
			this._startIndex = startIndex;
			this._length = length;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0001931E File Offset: 0x0001751E
		public override string ToString()
		{
			return new string(this._chars, this._startIndex, this._length);
		}

		// Token: 0x040001FD RID: 509
		private readonly char[] _chars;

		// Token: 0x040001FE RID: 510
		private readonly int _startIndex;

		// Token: 0x040001FF RID: 511
		private readonly int _length;
	}
}
