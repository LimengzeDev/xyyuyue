using System;

namespace YuYue.Model
{
	// Token: 0x02000023 RID: 35
	public class xy_zd_type
	{
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00003A3E File Offset: 0x00001C3E
		// (set) Token: 0x060002FF RID: 767 RVA: 0x00003A46 File Offset: 0x00001C46
		public int id { get; set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00003A4F File Offset: 0x00001C4F
		// (set) Token: 0x06000301 RID: 769 RVA: 0x00003A57 File Offset: 0x00001C57
		public string type_name { get; set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00003A60 File Offset: 0x00001C60
		// (set) Token: 0x06000303 RID: 771 RVA: 0x00003A68 File Offset: 0x00001C68
		public string call_index { get; set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00003A71 File Offset: 0x00001C71
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00003A79 File Offset: 0x00001C79
		public int sort_id { get; set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00003A82 File Offset: 0x00001C82
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00003A8A File Offset: 0x00001C8A
		public DateTime add_time { get; set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00003A93 File Offset: 0x00001C93
		// (set) Token: 0x06000309 RID: 777 RVA: 0x00003A9B File Offset: 0x00001C9B
		public Guid add_user_id { get; set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00003AA4 File Offset: 0x00001CA4
		// (set) Token: 0x0600030B RID: 779 RVA: 0x00003AAC File Offset: 0x00001CAC
		public DateTime last_update_time { get; set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00003AB5 File Offset: 0x00001CB5
		// (set) Token: 0x0600030D RID: 781 RVA: 0x00003ABD File Offset: 0x00001CBD
		public Guid last_update_user_id { get; set; }
	}
}
