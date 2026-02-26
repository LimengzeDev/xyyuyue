using System;
using Newtonsoft.Json;

namespace YuYue.Model
{
	// Token: 0x02000008 RID: 8
	public class auth_module_tree_CheckArr
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000248B File Offset: 0x0000068B
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00002493 File Offset: 0x00000693
		private string type { get; set; } = "0";

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000249C File Offset: 0x0000069C
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000024A4 File Offset: 0x000006A4
		[JsonProperty("checked")]
		private string Checked { get; set; } = "0";
	}
}
