using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000F5 RID: 245
	[Serializable]
	public sealed class EmptyCollection : ICollection, IEnumerable
	{
		// Token: 0x060006CD RID: 1741 RVA: 0x0001BB68 File Offset: 0x00019D68
		private EmptyCollection()
		{
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x0001BB74 File Offset: 0x00019D74
		public static EmptyCollection Instance
		{
			get
			{
				return EmptyCollection.s_instance;
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0001BB8B File Offset: 0x00019D8B
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0001BB90 File Offset: 0x00019D90
		public bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x0001BBA4 File Offset: 0x00019DA4
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0001BBB8 File Offset: 0x00019DB8
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0001BBCC File Offset: 0x00019DCC
		public IEnumerator GetEnumerator()
		{
			return NullEnumerator.Instance;
		}

		// Token: 0x040002A7 RID: 679
		private static readonly EmptyCollection s_instance = new EmptyCollection();
	}
}
