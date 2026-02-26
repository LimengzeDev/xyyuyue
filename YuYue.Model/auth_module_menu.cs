using System;
using System.Collections.Generic;

namespace YuYue.Model
{
	// Token: 0x02000005 RID: 5
	public class auth_module_menu
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000227C File Offset: 0x0000047C
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002284 File Offset: 0x00000484
		public string id { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0000228D File Offset: 0x0000048D
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002295 File Offset: 0x00000495
		public string parentId { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000229E File Offset: 0x0000049E
		// (set) Token: 0x06000045 RID: 69 RVA: 0x000022A6 File Offset: 0x000004A6
		public int depth { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000022AF File Offset: 0x000004AF
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000022B7 File Offset: 0x000004B7
		public string title { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000022C0 File Offset: 0x000004C0
		// (set) Token: 0x06000049 RID: 73 RVA: 0x000022C8 File Offset: 0x000004C8
		public string icon { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000022D1 File Offset: 0x000004D1
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000022D9 File Offset: 0x000004D9
		public int type { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000022E2 File Offset: 0x000004E2
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000022EA File Offset: 0x000004EA
		public string href { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000022F3 File Offset: 0x000004F3
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000022FB File Offset: 0x000004FB
		public string openType { get; set; } = "_iframe";

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002304 File Offset: 0x00000504
		// (set) Token: 0x06000051 RID: 81 RVA: 0x0000230C File Offset: 0x0000050C
		public List<auth_module_menu> children { get; set; }
	}
}
