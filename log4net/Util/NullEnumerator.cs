using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x02000102 RID: 258
	public sealed class NullEnumerator : IEnumerator
	{
		// Token: 0x06000768 RID: 1896 RVA: 0x0001D8B6 File Offset: 0x0001BAB6
		private NullEnumerator()
		{
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x0001D8C4 File Offset: 0x0001BAC4
		public static NullEnumerator Instance
		{
			get
			{
				return NullEnumerator.s_instance;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0001D8DB File Offset: 0x0001BADB
		public object Current
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0001D8E4 File Offset: 0x0001BAE4
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0001D8F7 File Offset: 0x0001BAF7
		public void Reset()
		{
		}

		// Token: 0x040002C6 RID: 710
		private static readonly NullEnumerator s_instance = new NullEnumerator();
	}
}
