using System;

namespace YuYue.Model
{
	// Token: 0x02000009 RID: 9
	public class auth_userInfo
	{
		// Token: 0x0600007E RID: 126 RVA: 0x000024CB File Offset: 0x000006CB
		public auth_userInfo()
		{
			this.Id = Guid.NewGuid();
			this.IsEnable = 1;
			this.AddTime = new DateTime?(DateTime.Now);
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000024FD File Offset: 0x000006FD
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00002505 File Offset: 0x00000705
		public Guid Id { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000250E File Offset: 0x0000070E
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00002516 File Offset: 0x00000716
		public string UserName { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000083 RID: 131 RVA: 0x0000251F File Offset: 0x0000071F
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00002527 File Offset: 0x00000727
		public string Pwd { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00002530 File Offset: 0x00000730
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00002538 File Offset: 0x00000738
		public string Cname { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002541 File Offset: 0x00000741
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00002549 File Offset: 0x00000749
		public int Sex { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00002552 File Offset: 0x00000752
		// (set) Token: 0x0600008A RID: 138 RVA: 0x0000255A File Offset: 0x0000075A
		public Guid DeptId { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00002563 File Offset: 0x00000763
		// (set) Token: 0x0600008C RID: 140 RVA: 0x0000256B File Offset: 0x0000076B
		public Guid PostId { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00002574 File Offset: 0x00000774
		// (set) Token: 0x0600008E RID: 142 RVA: 0x0000257C File Offset: 0x0000077C
		public string PostDesc { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002585 File Offset: 0x00000785
		// (set) Token: 0x06000090 RID: 144 RVA: 0x0000258D File Offset: 0x0000078D
		public int MinRoleType { get; set; } = 99;

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00002596 File Offset: 0x00000796
		// (set) Token: 0x06000092 RID: 146 RVA: 0x0000259E File Offset: 0x0000079E
		public string RoleIds { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000025A7 File Offset: 0x000007A7
		// (set) Token: 0x06000094 RID: 148 RVA: 0x000025AF File Offset: 0x000007AF
		public string Authority { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000025B8 File Offset: 0x000007B8
		// (set) Token: 0x06000096 RID: 150 RVA: 0x000025C0 File Offset: 0x000007C0
		public string MobilePhone { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000025C9 File Offset: 0x000007C9
		// (set) Token: 0x06000098 RID: 152 RVA: 0x000025D1 File Offset: 0x000007D1
		public string Email { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000025DA File Offset: 0x000007DA
		// (set) Token: 0x0600009A RID: 154 RVA: 0x000025E2 File Offset: 0x000007E2
		public string QQ { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000025EB File Offset: 0x000007EB
		// (set) Token: 0x0600009C RID: 156 RVA: 0x000025F3 File Offset: 0x000007F3
		public DateTime? LoginTime { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000025FC File Offset: 0x000007FC
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00002604 File Offset: 0x00000804
		public DateTime? AddTime { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600009F RID: 159 RVA: 0x0000260D File Offset: 0x0000080D
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00002615 File Offset: 0x00000815
		public int IsEnable { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x0000261E File Offset: 0x0000081E
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00002626 File Offset: 0x00000826
		public int Status { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x0000262F File Offset: 0x0000082F
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00002637 File Offset: 0x00000837
		public DateTime? EntryDate { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002640 File Offset: 0x00000840
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00002648 File Offset: 0x00000848
		public DateTime? DimissionDate { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00002651 File Offset: 0x00000851
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00002659 File Offset: 0x00000859
		public string Avatar { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002662 File Offset: 0x00000862
		// (set) Token: 0x060000AA RID: 170 RVA: 0x0000266A File Offset: 0x0000086A
		public string IdNo { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002673 File Offset: 0x00000873
		// (set) Token: 0x060000AC RID: 172 RVA: 0x0000267B File Offset: 0x0000087B
		public DateTime? Birthday { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00002684 File Offset: 0x00000884
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0000268C File Offset: 0x0000088C
		public string WXopenId { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00002695 File Offset: 0x00000895
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x0000269D File Offset: 0x0000089D
		public int ColumnId { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000026A6 File Offset: 0x000008A6
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x000026AE File Offset: 0x000008AE
		public string ColumnPath { get; set; }
	}
}
