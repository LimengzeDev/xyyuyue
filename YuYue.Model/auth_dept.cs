using System;

namespace YuYue.Model
{
	// Token: 0x02000002 RID: 2
	public class auth_dept
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public auth_dept()
		{
			this.Id = Guid.NewGuid();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002063 File Offset: 0x00000263
		// (set) Token: 0x06000003 RID: 3 RVA: 0x0000206B File Offset: 0x0000026B
		public Guid Id { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002074 File Offset: 0x00000274
		// (set) Token: 0x06000005 RID: 5 RVA: 0x0000207C File Offset: 0x0000027C
		public string DeptName { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002085 File Offset: 0x00000285
		// (set) Token: 0x06000007 RID: 7 RVA: 0x0000208D File Offset: 0x0000028D
		public int OrderId { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002096 File Offset: 0x00000296
		// (set) Token: 0x06000009 RID: 9 RVA: 0x0000209E File Offset: 0x0000029E
		public int ParentId { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000020A7 File Offset: 0x000002A7
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000020AF File Offset: 0x000002AF
		public string Authority { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020B8 File Offset: 0x000002B8
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000020C0 File Offset: 0x000002C0
		public string AuthorityM { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000020C9 File Offset: 0x000002C9
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000020D1 File Offset: 0x000002D1
		public string DeptPath { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000020DA File Offset: 0x000002DA
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000020E2 File Offset: 0x000002E2
		public int DeptDepth { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000020EB File Offset: 0x000002EB
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000020F3 File Offset: 0x000002F3
		public int ColumnId { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000020FC File Offset: 0x000002FC
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002104 File Offset: 0x00000304
		public string ColumnPath { get; set; }
	}
}
