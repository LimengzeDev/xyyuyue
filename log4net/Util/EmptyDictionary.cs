using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000F6 RID: 246
	[Serializable]
	public sealed class EmptyDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060006D5 RID: 1749 RVA: 0x0001BBEF File Offset: 0x00019DEF
		private EmptyDictionary()
		{
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0001BBFC File Offset: 0x00019DFC
		public static EmptyDictionary Instance
		{
			get
			{
				return EmptyDictionary.s_instance;
			}
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0001BC13 File Offset: 0x00019E13
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x0001BC18 File Offset: 0x00019E18
		public bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x0001BC2C File Offset: 0x00019E2C
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x0001BC40 File Offset: 0x00019E40
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001BC54 File Offset: 0x00019E54
		IEnumerator IEnumerable.GetEnumerator()
		{
			return NullEnumerator.Instance;
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0001BC6B File Offset: 0x00019E6B
		public void Add(object key, object value)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0001BC73 File Offset: 0x00019E73
		public void Clear()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0001BC7C File Offset: 0x00019E7C
		public bool Contains(object key)
		{
			return false;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0001BC90 File Offset: 0x00019E90
		public IDictionaryEnumerator GetEnumerator()
		{
			return NullDictionaryEnumerator.Instance;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001BCA7 File Offset: 0x00019EA7
		public void Remove(object key)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x0001BCB0 File Offset: 0x00019EB0
		public bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0001BCC4 File Offset: 0x00019EC4
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0001BCD8 File Offset: 0x00019ED8
		public ICollection Keys
		{
			get
			{
				return EmptyCollection.Instance;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0001BCF0 File Offset: 0x00019EF0
		public ICollection Values
		{
			get
			{
				return EmptyCollection.Instance;
			}
		}

		// Token: 0x17000173 RID: 371
		public object this[object key]
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x040002A8 RID: 680
		private static readonly EmptyDictionary s_instance = new EmptyDictionary();
	}
}
