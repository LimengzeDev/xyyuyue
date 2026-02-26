using System;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000AE RID: 174
	public class RawPropertyLayout : IRawLayout
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00014024 File Offset: 0x00012224
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x0001403C File Offset: 0x0001223C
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

		// Token: 0x060004F0 RID: 1264 RVA: 0x00014048 File Offset: 0x00012248
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.LookupProperty(this.m_key);
		}

		// Token: 0x04000210 RID: 528
		private string m_key;
	}
}
