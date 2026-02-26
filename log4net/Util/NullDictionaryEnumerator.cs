using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x02000101 RID: 257
	public sealed class NullDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x0600075F RID: 1887 RVA: 0x0001D84F File Offset: 0x0001BA4F
		private NullDictionaryEnumerator()
		{
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x0001D85C File Offset: 0x0001BA5C
		public static NullDictionaryEnumerator Instance
		{
			get
			{
				return NullDictionaryEnumerator.s_instance;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x0001D873 File Offset: 0x0001BA73
		public object Current
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0001D87C File Offset: 0x0001BA7C
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0001D88F File Offset: 0x0001BA8F
		public void Reset()
		{
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x0001D892 File Offset: 0x0001BA92
		public object Key
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x0001D89A File Offset: 0x0001BA9A
		public object Value
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0001D8A2 File Offset: 0x0001BAA2
		public DictionaryEntry Entry
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x040002C5 RID: 709
		private static readonly NullDictionaryEnumerator s_instance = new NullDictionaryEnumerator();
	}
}
