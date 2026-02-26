using System;

namespace YuYue.Model
{
	// Token: 0x02000003 RID: 3
	public class auth_module
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000016 RID: 22 RVA: 0x0000210D File Offset: 0x0000030D
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002115 File Offset: 0x00000315
		public string ModuleId { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000211E File Offset: 0x0000031E
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002126 File Offset: 0x00000326
		public string ModuleName { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000212F File Offset: 0x0000032F
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002137 File Offset: 0x00000337
		public string ModuleUrl { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002140 File Offset: 0x00000340
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002148 File Offset: 0x00000348
		public string ParentModuleId { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002151 File Offset: 0x00000351
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002159 File Offset: 0x00000359
		public string ModulePath { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002162 File Offset: 0x00000362
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000216A File Offset: 0x0000036A
		public int ModuleDepth { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002173 File Offset: 0x00000373
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000217B File Offset: 0x0000037B
		public string ModuleIcon { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002184 File Offset: 0x00000384
		// (set) Token: 0x06000025 RID: 37 RVA: 0x0000218C File Offset: 0x0000038C
		public int ModuleType { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002195 File Offset: 0x00000395
		// (set) Token: 0x06000027 RID: 39 RVA: 0x0000219D File Offset: 0x0000039D
		public string ButtonID { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000021A6 File Offset: 0x000003A6
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000021AE File Offset: 0x000003AE
		public int IsShow { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000021B7 File Offset: 0x000003B7
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000021BF File Offset: 0x000003BF
		public int OrderId { get; set; }
	}
}
