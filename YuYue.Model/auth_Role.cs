using System;

namespace YuYue.Model
{
	// Token: 0x02000006 RID: 6
	public class auth_Role
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00002328 File Offset: 0x00000528
		public auth_Role()
		{
			this.Id = Guid.NewGuid();
			this.CreateTime = DateTime.Now;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002346 File Offset: 0x00000546
		// (set) Token: 0x06000055 RID: 85 RVA: 0x0000234E File Offset: 0x0000054E
		public Guid Id { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002357 File Offset: 0x00000557
		// (set) Token: 0x06000057 RID: 87 RVA: 0x0000235F File Offset: 0x0000055F
		public string RoleKey { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002368 File Offset: 0x00000568
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002370 File Offset: 0x00000570
		public string RoleName { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002379 File Offset: 0x00000579
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002381 File Offset: 0x00000581
		public int RoleType { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005C RID: 92 RVA: 0x0000238A File Offset: 0x0000058A
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00002392 File Offset: 0x00000592
		public string Authority { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005E RID: 94 RVA: 0x0000239B File Offset: 0x0000059B
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000023A3 File Offset: 0x000005A3
		public string AuthorityM { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000023AC File Offset: 0x000005AC
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000023B4 File Offset: 0x000005B4
		public DateTime CreateTime { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000023BD File Offset: 0x000005BD
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000023C5 File Offset: 0x000005C5
		public int OrderId { get; set; }
	}
}
