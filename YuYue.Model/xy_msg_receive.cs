using System;

namespace YuYue.Model
{
	// Token: 0x02000019 RID: 25
	public class xy_msg_receive
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600023C RID: 572 RVA: 0x000033D2 File Offset: 0x000015D2
		// (set) Token: 0x0600023D RID: 573 RVA: 0x000033DA File Offset: 0x000015DA
		public Guid id { get; set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600023E RID: 574 RVA: 0x000033E3 File Offset: 0x000015E3
		// (set) Token: 0x0600023F RID: 575 RVA: 0x000033EB File Offset: 0x000015EB
		public Guid msgId { get; set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000240 RID: 576 RVA: 0x000033F4 File Offset: 0x000015F4
		// (set) Token: 0x06000241 RID: 577 RVA: 0x000033FC File Offset: 0x000015FC
		public string cateId { get; set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00003405 File Offset: 0x00001605
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000340D File Offset: 0x0000160D
		public string catePath { get; set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00003416 File Offset: 0x00001616
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000341E File Offset: 0x0000161E
		public Guid userId { get; set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00003427 File Offset: 0x00001627
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000342F File Offset: 0x0000162F
		public int isRead { get; set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00003438 File Offset: 0x00001638
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00003440 File Offset: 0x00001640
		public DateTime read_time { get; set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00003449 File Offset: 0x00001649
		// (set) Token: 0x0600024B RID: 587 RVA: 0x00003451 File Offset: 0x00001651
		public string msg_title { get; set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000345A File Offset: 0x0000165A
		// (set) Token: 0x0600024D RID: 589 RVA: 0x00003462 File Offset: 0x00001662
		public string msg_content { get; set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000346B File Offset: 0x0000166B
		// (set) Token: 0x0600024F RID: 591 RVA: 0x00003473 File Offset: 0x00001673
		public DateTime send_time { get; set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000347C File Offset: 0x0000167C
		// (set) Token: 0x06000251 RID: 593 RVA: 0x00003484 File Offset: 0x00001684
		public DateTime push_time { get; set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000348D File Offset: 0x0000168D
		// (set) Token: 0x06000253 RID: 595 RVA: 0x00003495 File Offset: 0x00001695
		public string gt_result { get; set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000349E File Offset: 0x0000169E
		// (set) Token: 0x06000255 RID: 597 RVA: 0x000034A6 File Offset: 0x000016A6
		public string gt_taskId { get; set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000256 RID: 598 RVA: 0x000034AF File Offset: 0x000016AF
		// (set) Token: 0x06000257 RID: 599 RVA: 0x000034B7 File Offset: 0x000016B7
		public string gt_status { get; set; }
	}
}
