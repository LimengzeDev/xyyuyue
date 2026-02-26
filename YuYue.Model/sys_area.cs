using System;

namespace YuYue.Model
{
	// Token: 0x0200000D RID: 13
	public class sys_area
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00002856 File Offset: 0x00000A56
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x0000285E File Offset: 0x00000A5E
		public int AreaId { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00002867 File Offset: 0x00000A67
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x0000286F File Offset: 0x00000A6F
		public int ParentId { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00002878 File Offset: 0x00000A78
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00002880 File Offset: 0x00000A80
		public string AreaPath { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00002889 File Offset: 0x00000A89
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00002891 File Offset: 0x00000A91
		public int AreaDepth { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000EC RID: 236 RVA: 0x0000289A File Offset: 0x00000A9A
		// (set) Token: 0x060000ED RID: 237 RVA: 0x000028A2 File Offset: 0x00000AA2
		public string Code { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000028AB File Offset: 0x00000AAB
		// (set) Token: 0x060000EF RID: 239 RVA: 0x000028B3 File Offset: 0x00000AB3
		public string ParentCode { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000028BC File Offset: 0x00000ABC
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x000028C4 File Offset: 0x00000AC4
		public string Name { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000028CD File Offset: 0x00000ACD
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x000028D5 File Offset: 0x00000AD5
		public string MergerName { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000028DE File Offset: 0x00000ADE
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x000028E6 File Offset: 0x00000AE6
		public string ShortName { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x000028EF File Offset: 0x00000AEF
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x000028F7 File Offset: 0x00000AF7
		public string MergerShortName { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00002900 File Offset: 0x00000B00
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00002908 File Offset: 0x00000B08
		public int LevelType { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00002911 File Offset: 0x00000B11
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00002919 File Offset: 0x00000B19
		public string CityCode { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00002922 File Offset: 0x00000B22
		// (set) Token: 0x060000FD RID: 253 RVA: 0x0000292A File Offset: 0x00000B2A
		public string ZipCode { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00002933 File Offset: 0x00000B33
		// (set) Token: 0x060000FF RID: 255 RVA: 0x0000293B File Offset: 0x00000B3B
		public string Pinyin { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00002944 File Offset: 0x00000B44
		// (set) Token: 0x06000101 RID: 257 RVA: 0x0000294C File Offset: 0x00000B4C
		public string Jianpin { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00002955 File Offset: 0x00000B55
		// (set) Token: 0x06000103 RID: 259 RVA: 0x0000295D File Offset: 0x00000B5D
		public string FirstChar { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00002966 File Offset: 0x00000B66
		// (set) Token: 0x06000105 RID: 261 RVA: 0x0000296E File Offset: 0x00000B6E
		public string Lng { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00002977 File Offset: 0x00000B77
		// (set) Token: 0x06000107 RID: 263 RVA: 0x0000297F File Offset: 0x00000B7F
		public string Lat { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00002988 File Offset: 0x00000B88
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00002990 File Offset: 0x00000B90
		public string Remarks { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00002999 File Offset: 0x00000B99
		// (set) Token: 0x0600010B RID: 267 RVA: 0x000029A1 File Offset: 0x00000BA1
		public int SortId { get; set; }
	}
}
