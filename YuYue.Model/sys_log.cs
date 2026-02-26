using System;

namespace YuYue.Model
{
	// Token: 0x02000010 RID: 16
	public class sys_log
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00002BED File Offset: 0x00000DED
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public Guid id { get; set; } = Guid.NewGuid();

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00002BFE File Offset: 0x00000DFE
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00002C06 File Offset: 0x00000E06
		public Guid user_id { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00002C0F File Offset: 0x00000E0F
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00002C17 File Offset: 0x00000E17
		public string user_cname { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00002C20 File Offset: 0x00000E20
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00002C28 File Offset: 0x00000E28
		public string module_id { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00002C31 File Offset: 0x00000E31
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00002C39 File Offset: 0x00000E39
		public string action_name { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00002C42 File Offset: 0x00000E42
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00002C4A File Offset: 0x00000E4A
		public string remark { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00002C53 File Offset: 0x00000E53
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00002C5B File Offset: 0x00000E5B
		public string user_ip { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00002C64 File Offset: 0x00000E64
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00002C6C File Offset: 0x00000E6C
		public string browser { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00002C75 File Offset: 0x00000E75
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00002C7D File Offset: 0x00000E7D
		public string OS { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00002C86 File Offset: 0x00000E86
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00002C8E File Offset: 0x00000E8E
		public string UrlReferrer { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00002C97 File Offset: 0x00000E97
		// (set) Token: 0x06000164 RID: 356 RVA: 0x00002C9F File Offset: 0x00000E9F
		public string UrlReferrerArgs { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00002CA8 File Offset: 0x00000EA8
		// (set) Token: 0x06000166 RID: 358 RVA: 0x00002CB0 File Offset: 0x00000EB0
		public string CallMethod { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00002CB9 File Offset: 0x00000EB9
		// (set) Token: 0x06000168 RID: 360 RVA: 0x00002CC1 File Offset: 0x00000EC1
		public string CallMethodArgs { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00002CCA File Offset: 0x00000ECA
		// (set) Token: 0x0600016A RID: 362 RVA: 0x00002CD2 File Offset: 0x00000ED2
		public string RequestType { get; set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00002CDB File Offset: 0x00000EDB
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00002CE3 File Offset: 0x00000EE3
		public DateTime add_time { get; set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00002CEC File Offset: 0x00000EEC
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00002CF4 File Offset: 0x00000EF4
		public string StausText { get; set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00002CFD File Offset: 0x00000EFD
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00002D05 File Offset: 0x00000F05
		public int ColumnId { get; set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00002D0E File Offset: 0x00000F0E
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00002D16 File Offset: 0x00000F16
		public string ColumnPath { get; set; }
	}
}
