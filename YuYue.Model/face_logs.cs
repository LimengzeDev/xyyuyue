using System;

namespace YuYue.Model
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class face_logs
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000027C6 File Offset: 0x000009C6
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x000027BD File Offset: 0x000009BD
		public Guid Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000027D7 File Offset: 0x000009D7
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x000027CE File Offset: 0x000009CE
		public int? ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000027E8 File Offset: 0x000009E8
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x000027DF File Offset: 0x000009DF
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000027F9 File Offset: 0x000009F9
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x000027F0 File Offset: 0x000009F0
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000DB RID: 219 RVA: 0x0000280A File Offset: 0x00000A0A
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00002801 File Offset: 0x00000A01
		public int? TotalNum
		{
			get
			{
				return this._totalnum;
			}
			set
			{
				this._totalnum = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000DD RID: 221 RVA: 0x0000281B File Offset: 0x00000A1B
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00002812 File Offset: 0x00000A12
		public int? SucessNum
		{
			get
			{
				return this._sucessnum;
			}
			set
			{
				this._sucessnum = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000DF RID: 223 RVA: 0x0000282C File Offset: 0x00000A2C
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00002823 File Offset: 0x00000A23
		public int? FailedNum
		{
			get
			{
				return this._failednum;
			}
			set
			{
				this._failednum = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000283D File Offset: 0x00000A3D
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00002834 File Offset: 0x00000A34
		public string Comment
		{
			get
			{
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0000284E File Offset: 0x00000A4E
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00002845 File Offset: 0x00000A45
		public string SeriaNo
		{
			get
			{
				return this._seriano;
			}
			set
			{
				this._seriano = value;
			}
		}

		// Token: 0x04000064 RID: 100
		private Guid _id;

		// Token: 0x04000065 RID: 101
		private int? _columnid;

		// Token: 0x04000066 RID: 102
		private string _columnpath;

		// Token: 0x04000067 RID: 103
		private DateTime? _createdate;

		// Token: 0x04000068 RID: 104
		private int? _totalnum;

		// Token: 0x04000069 RID: 105
		private int? _sucessnum;

		// Token: 0x0400006A RID: 106
		private int? _failednum;

		// Token: 0x0400006B RID: 107
		private string _comment;

		// Token: 0x0400006C RID: 108
		private string _seriano;
	}
}
