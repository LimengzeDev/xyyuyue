using System;

namespace YuYue.Common
{
	// Token: 0x02000008 RID: 8
	public class DataResult
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000026F6 File Offset: 0x000008F6
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000026FE File Offset: 0x000008FE
		public int code { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002707 File Offset: 0x00000907
		// (set) Token: 0x06000036 RID: 54 RVA: 0x0000270F File Offset: 0x0000090F
		public string msg { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002718 File Offset: 0x00000918
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002720 File Offset: 0x00000920
		public object data { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002729 File Offset: 0x00000929
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002731 File Offset: 0x00000931
		public int count { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000273A File Offset: 0x0000093A
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002742 File Offset: 0x00000942
		public string name { get; set; } = "";
	}
}
