using System;

namespace YuYue.Model
{
	// Token: 0x02000024 RID: 36
	public class xy_zd_value
	{
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00003ACE File Offset: 0x00001CCE
		// (set) Token: 0x06000310 RID: 784 RVA: 0x00003AD6 File Offset: 0x00001CD6
		public int id { get; set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00003ADF File Offset: 0x00001CDF
		// (set) Token: 0x06000312 RID: 786 RVA: 0x00003AE7 File Offset: 0x00001CE7
		public int type_id { get; set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00003AF0 File Offset: 0x00001CF0
		// (set) Token: 0x06000314 RID: 788 RVA: 0x00003AF8 File Offset: 0x00001CF8
		public string zd_name { get; set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00003B01 File Offset: 0x00001D01
		// (set) Token: 0x06000316 RID: 790 RVA: 0x00003B09 File Offset: 0x00001D09
		public string zd_code { get; set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00003B12 File Offset: 0x00001D12
		// (set) Token: 0x06000318 RID: 792 RVA: 0x00003B1A File Offset: 0x00001D1A
		public string description { get; set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00003B23 File Offset: 0x00001D23
		// (set) Token: 0x0600031A RID: 794 RVA: 0x00003B2B File Offset: 0x00001D2B
		public string parent_code { get; set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00003B34 File Offset: 0x00001D34
		// (set) Token: 0x0600031C RID: 796 RVA: 0x00003B3C File Offset: 0x00001D3C
		public int sort_id { get; set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00003B45 File Offset: 0x00001D45
		// (set) Token: 0x0600031E RID: 798 RVA: 0x00003B4D File Offset: 0x00001D4D
		public DateTime add_time { get; set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00003B56 File Offset: 0x00001D56
		// (set) Token: 0x06000320 RID: 800 RVA: 0x00003B5E File Offset: 0x00001D5E
		public Guid add_user_id { get; set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00003B67 File Offset: 0x00001D67
		// (set) Token: 0x06000322 RID: 802 RVA: 0x00003B6F File Offset: 0x00001D6F
		public DateTime last_update_time { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00003B78 File Offset: 0x00001D78
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00003B80 File Offset: 0x00001D80
		public Guid last_update_user_id { get; set; }
	}
}
