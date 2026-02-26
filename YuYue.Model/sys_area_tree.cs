using System;
using System.Collections.Generic;

namespace YuYue.Model
{
	// Token: 0x0200000E RID: 14
	public class sys_area_tree
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600010D RID: 269 RVA: 0x000029B2 File Offset: 0x00000BB2
		// (set) Token: 0x0600010E RID: 270 RVA: 0x000029BA File Offset: 0x00000BBA
		public string id { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000029C3 File Offset: 0x00000BC3
		// (set) Token: 0x06000110 RID: 272 RVA: 0x000029CB File Offset: 0x00000BCB
		public string parentId { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000111 RID: 273 RVA: 0x000029D4 File Offset: 0x00000BD4
		// (set) Token: 0x06000112 RID: 274 RVA: 0x000029DC File Offset: 0x00000BDC
		public string name { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000029E5 File Offset: 0x00000BE5
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000029ED File Offset: 0x00000BED
		public string isParent { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000029F6 File Offset: 0x00000BF6
		// (set) Token: 0x06000116 RID: 278 RVA: 0x000029FE File Offset: 0x00000BFE
		public string icon { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00002A07 File Offset: 0x00000C07
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00002A0F File Offset: 0x00000C0F
		public List<sys_area_tree> children { get; set; } = new List<sys_area_tree>();
	}
}
