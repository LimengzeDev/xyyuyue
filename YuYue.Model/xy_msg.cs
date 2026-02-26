using System;

namespace YuYue.Model
{
	// Token: 0x02000017 RID: 23
	public class xy_msg
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000202 RID: 514 RVA: 0x000031E6 File Offset: 0x000013E6
		// (set) Token: 0x06000203 RID: 515 RVA: 0x000031EE File Offset: 0x000013EE
		public Guid id { get; set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000204 RID: 516 RVA: 0x000031F7 File Offset: 0x000013F7
		// (set) Token: 0x06000205 RID: 517 RVA: 0x000031FF File Offset: 0x000013FF
		public string cateId { get; set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00003208 File Offset: 0x00001408
		// (set) Token: 0x06000207 RID: 519 RVA: 0x00003210 File Offset: 0x00001410
		public string catePath { get; set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00003219 File Offset: 0x00001419
		// (set) Token: 0x06000209 RID: 521 RVA: 0x00003221 File Offset: 0x00001421
		public string businessId { get; set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000322A File Offset: 0x0000142A
		// (set) Token: 0x0600020B RID: 523 RVA: 0x00003232 File Offset: 0x00001432
		public DateTime send_time { get; set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000323B File Offset: 0x0000143B
		// (set) Token: 0x0600020D RID: 525 RVA: 0x00003243 File Offset: 0x00001443
		public Guid send_userId { get; set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000324C File Offset: 0x0000144C
		// (set) Token: 0x0600020F RID: 527 RVA: 0x00003254 File Offset: 0x00001454
		public int msg_type { get; set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000325D File Offset: 0x0000145D
		// (set) Token: 0x06000211 RID: 529 RVA: 0x00003265 File Offset: 0x00001465
		public int receive_type { get; set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000326E File Offset: 0x0000146E
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00003276 File Offset: 0x00001476
		public int receive_num { get; set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000327F File Offset: 0x0000147F
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00003287 File Offset: 0x00001487
		public string msg_title { get; set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00003290 File Offset: 0x00001490
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00003298 File Offset: 0x00001498
		public string msg_content { get; set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000218 RID: 536 RVA: 0x000032A1 File Offset: 0x000014A1
		// (set) Token: 0x06000219 RID: 537 RVA: 0x000032A9 File Offset: 0x000014A9
		public string gt_result { get; set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600021A RID: 538 RVA: 0x000032B2 File Offset: 0x000014B2
		// (set) Token: 0x0600021B RID: 539 RVA: 0x000032BA File Offset: 0x000014BA
		public string gt_taskId { get; set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600021C RID: 540 RVA: 0x000032C3 File Offset: 0x000014C3
		// (set) Token: 0x0600021D RID: 541 RVA: 0x000032CB File Offset: 0x000014CB
		public string gt_status { get; set; }
	}
}
