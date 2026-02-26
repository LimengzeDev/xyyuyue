using System;

namespace YuYue.Common
{
	// Token: 0x02000009 RID: 9
	public class DataResultMore : DataResult
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000275E File Offset: 0x0000095E
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002766 File Offset: 0x00000966
		public object data1 { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000276F File Offset: 0x0000096F
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002777 File Offset: 0x00000977
		public object data2 { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002780 File Offset: 0x00000980
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002788 File Offset: 0x00000988
		public object data3 { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002791 File Offset: 0x00000991
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002799 File Offset: 0x00000999
		public object data4 { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000027A2 File Offset: 0x000009A2
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000027AA File Offset: 0x000009AA
		public int recordCount { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000027B3 File Offset: 0x000009B3
		// (set) Token: 0x06000049 RID: 73 RVA: 0x000027BB File Offset: 0x000009BB
		public int pageCount { get; set; }
	}
}
