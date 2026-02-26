using System;
using System.Collections;

namespace log4net.Repository
{
	// Token: 0x020000D3 RID: 211
	public class ConfigurationChangedEventArgs : EventArgs
	{
		// Token: 0x06000635 RID: 1589 RVA: 0x00019A51 File Offset: 0x00017C51
		public ConfigurationChangedEventArgs(ICollection configurationMessages)
		{
			this.configurationMessages = configurationMessages;
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x00019A64 File Offset: 0x00017C64
		public ICollection ConfigurationMessages
		{
			get
			{
				return this.configurationMessages;
			}
		}

		// Token: 0x04000286 RID: 646
		private readonly ICollection configurationMessages;
	}
}
