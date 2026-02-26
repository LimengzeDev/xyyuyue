using System;

namespace YuYue.Model
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class face_delete_log
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x000026C8 File Offset: 0x000008C8
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x000026BF File Offset: 0x000008BF
		public Guid ID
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000026D9 File Offset: 0x000008D9
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x000026D0 File Offset: 0x000008D0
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

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000026EA File Offset: 0x000008EA
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000026E1 File Offset: 0x000008E1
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

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000026FB File Offset: 0x000008FB
		// (set) Token: 0x060000BA RID: 186 RVA: 0x000026F2 File Offset: 0x000008F2
		public int? DelType
		{
			get
			{
				return this._deltype;
			}
			set
			{
				this._deltype = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000270C File Offset: 0x0000090C
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00002703 File Offset: 0x00000903
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000BF RID: 191 RVA: 0x0000271D File Offset: 0x0000091D
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00002714 File Offset: 0x00000914
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x04000056 RID: 86
		private Guid _id;

		// Token: 0x04000057 RID: 87
		private int? _columnid;

		// Token: 0x04000058 RID: 88
		private Guid _userid;

		// Token: 0x04000059 RID: 89
		private int? _deltype;

		// Token: 0x0400005A RID: 90
		private string _name;

		// Token: 0x0400005B RID: 91
		private DateTime? _createtime;
	}
}
