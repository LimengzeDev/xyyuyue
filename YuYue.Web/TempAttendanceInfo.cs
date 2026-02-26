using System;
using System.Data;

// Token: 0x0200000D RID: 13
public class TempAttendanceInfo
{
	// Token: 0x17000030 RID: 48
	// (get) Token: 0x0600005C RID: 92 RVA: 0x0000370A File Offset: 0x0000190A
	// (set) Token: 0x0600005D RID: 93 RVA: 0x00003712 File Offset: 0x00001912
	public int All { get; set; }

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x0600005E RID: 94 RVA: 0x0000371B File Offset: 0x0000191B
	// (set) Token: 0x0600005F RID: 95 RVA: 0x00003723 File Offset: 0x00001923
	public int Late { get; set; }

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x06000060 RID: 96 RVA: 0x0000372C File Offset: 0x0000192C
	// (set) Token: 0x06000061 RID: 97 RVA: 0x00003734 File Offset: 0x00001934
	public int Lack { get; set; }

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06000062 RID: 98 RVA: 0x0000373D File Offset: 0x0000193D
	// (set) Token: 0x06000063 RID: 99 RVA: 0x00003745 File Offset: 0x00001945
	public int Actual { get; set; }

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x06000064 RID: 100 RVA: 0x0000374E File Offset: 0x0000194E
	// (set) Token: 0x06000065 RID: 101 RVA: 0x00003756 File Offset: 0x00001956
	public DataTable lstUser { get; set; }

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000066 RID: 102 RVA: 0x0000375F File Offset: 0x0000195F
	// (set) Token: 0x06000067 RID: 103 RVA: 0x00003767 File Offset: 0x00001967
	public string TimeSpan { get; set; }

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000068 RID: 104 RVA: 0x00003770 File Offset: 0x00001970
	// (set) Token: 0x06000069 RID: 105 RVA: 0x00003778 File Offset: 0x00001978
	public DateTime BeginTime { get; set; }

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600006A RID: 106 RVA: 0x00003781 File Offset: 0x00001981
	// (set) Token: 0x0600006B RID: 107 RVA: 0x00003789 File Offset: 0x00001989
	public DateTime EndTime { get; set; }
}
