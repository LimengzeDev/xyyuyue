using System;
using System.Collections.Generic;

namespace YuYue.Model
{
	// Token: 0x02000007 RID: 7
	public class auth_module_tree
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000023CE File Offset: 0x000005CE
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000023D6 File Offset: 0x000005D6
		public string id { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000023DF File Offset: 0x000005DF
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000023E7 File Offset: 0x000005E7
		public string parentId { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000023F0 File Offset: 0x000005F0
		// (set) Token: 0x06000069 RID: 105 RVA: 0x000023F8 File Offset: 0x000005F8
		public int depth { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002401 File Offset: 0x00000601
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00002409 File Offset: 0x00000609
		public string title { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002412 File Offset: 0x00000612
		// (set) Token: 0x0600006D RID: 109 RVA: 0x0000241A File Offset: 0x0000061A
		public string field { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002423 File Offset: 0x00000623
		// (set) Token: 0x0600006F RID: 111 RVA: 0x0000242B File Offset: 0x0000062B
		public string href { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002434 File Offset: 0x00000634
		// (set) Token: 0x06000071 RID: 113 RVA: 0x0000243C File Offset: 0x0000063C
		public bool spread { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002445 File Offset: 0x00000645
		// (set) Token: 0x06000073 RID: 115 RVA: 0x0000244D File Offset: 0x0000064D
		public string checkArr { get; set; } = "0";

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002456 File Offset: 0x00000656
		// (set) Token: 0x06000075 RID: 117 RVA: 0x0000245E File Offset: 0x0000065E
		public bool disabled { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002467 File Offset: 0x00000667
		// (set) Token: 0x06000077 RID: 119 RVA: 0x0000246F File Offset: 0x0000066F
		public List<auth_module_tree> children { get; set; }
	}
}
