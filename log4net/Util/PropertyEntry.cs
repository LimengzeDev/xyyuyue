using System;

namespace log4net.Util
{
	// Token: 0x0200010B RID: 267
	public class PropertyEntry
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x0001F1E4 File Offset: 0x0001D3E4
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x0001F1FC File Offset: 0x0001D3FC
		public string Key
		{
			get
			{
				return this.m_key;
			}
			set
			{
				this.m_key = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x0001F208 File Offset: 0x0001D408
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x0001F220 File Offset: 0x0001D420
		public object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0001F22C File Offset: 0x0001D42C
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"PropertyEntry(Key=",
				this.m_key,
				", Value=",
				this.m_value,
				")"
			});
		}

		// Token: 0x040002E0 RID: 736
		private string m_key = null;

		// Token: 0x040002E1 RID: 737
		private object m_value = null;
	}
}
