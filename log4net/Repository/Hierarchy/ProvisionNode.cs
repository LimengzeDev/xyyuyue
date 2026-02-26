using System;
using System.Collections;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000CF RID: 207
	internal sealed class ProvisionNode : ArrayList
	{
		// Token: 0x0600061D RID: 1565 RVA: 0x00017D44 File Offset: 0x00015F44
		internal ProvisionNode(Logger log)
		{
			this.Add(log);
		}
	}
}
