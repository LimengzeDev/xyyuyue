using System;

namespace YuYue.Model
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class face_lib
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002736 File Offset: 0x00000936
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x0000272D File Offset: 0x0000092D
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002747 File Offset: 0x00000947
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x0000273E File Offset: 0x0000093E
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00002758 File Offset: 0x00000958
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x0000274F File Offset: 0x0000094F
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

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00002769 File Offset: 0x00000969
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00002760 File Offset: 0x00000960
		public string PicPath
		{
			get
			{
				return this._picpath;
			}
			set
			{
				this._picpath = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000CA RID: 202 RVA: 0x0000277A File Offset: 0x0000097A
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00002771 File Offset: 0x00000971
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000CC RID: 204 RVA: 0x0000278B File Offset: 0x0000098B
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00002782 File Offset: 0x00000982
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000CE RID: 206 RVA: 0x0000279C File Offset: 0x0000099C
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002793 File Offset: 0x00000993
		public long? timestamp
		{
			get
			{
				return this._timestamp;
			}
			set
			{
				this._timestamp = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x000027AD File Offset: 0x000009AD
		// (set) Token: 0x060000CF RID: 207 RVA: 0x000027A4 File Offset: 0x000009A4
		public int? status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x0400005C RID: 92
		private Guid _userid;

		// Token: 0x0400005D RID: 93
		private int? _columnid;

		// Token: 0x0400005E RID: 94
		private string _columnpath;

		// Token: 0x0400005F RID: 95
		private string _picpath;

		// Token: 0x04000060 RID: 96
		private DateTime? _createdate;

		// Token: 0x04000061 RID: 97
		private DateTime? _lasteditdate;

		// Token: 0x04000062 RID: 98
		private long? _timestamp;

		// Token: 0x04000063 RID: 99
		private int? _status;
	}
}
