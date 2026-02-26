using System;

namespace log4net.Util
{
	// Token: 0x020000F7 RID: 247
	public class FormattingInfo
	{
		// Token: 0x060006E8 RID: 1768 RVA: 0x0001BD2F File Offset: 0x00019F2F
		public FormattingInfo()
		{
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0001BD53 File Offset: 0x00019F53
		public FormattingInfo(int min, int max, bool leftAlign)
		{
			this.m_min = min;
			this.m_max = max;
			this.m_leftAlign = leftAlign;
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x0001BD8C File Offset: 0x00019F8C
		// (set) Token: 0x060006EB RID: 1771 RVA: 0x0001BDA4 File Offset: 0x00019FA4
		public int Min
		{
			get
			{
				return this.m_min;
			}
			set
			{
				this.m_min = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x0001BDB0 File Offset: 0x00019FB0
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x0001BDC8 File Offset: 0x00019FC8
		public int Max
		{
			get
			{
				return this.m_max;
			}
			set
			{
				this.m_max = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0001BDD4 File Offset: 0x00019FD4
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x0001BDEC File Offset: 0x00019FEC
		public bool LeftAlign
		{
			get
			{
				return this.m_leftAlign;
			}
			set
			{
				this.m_leftAlign = value;
			}
		}

		// Token: 0x040002A9 RID: 681
		private int m_min = -1;

		// Token: 0x040002AA RID: 682
		private int m_max = int.MaxValue;

		// Token: 0x040002AB RID: 683
		private bool m_leftAlign = false;
	}
}
