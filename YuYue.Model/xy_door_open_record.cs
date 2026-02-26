using System;

namespace YuYue.Model
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class xy_door_open_record
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00002EDA File Offset: 0x000010DA
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00002ED1 File Offset: 0x000010D1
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

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00002EEB File Offset: 0x000010EB
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00002EE2 File Offset: 0x000010E2
		public int ColumnId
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

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00002EFC File Offset: 0x000010FC
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00002EF3 File Offset: 0x000010F3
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

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00002F0D File Offset: 0x0000110D
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00002F04 File Offset: 0x00001104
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

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00002F1E File Offset: 0x0000111E
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00002F15 File Offset: 0x00001115
		public Guid PlaceId
		{
			get
			{
				return this._placeid;
			}
			set
			{
				this._placeid = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00002F2F File Offset: 0x0000112F
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00002F26 File Offset: 0x00001126
		public string SerialNo
		{
			get
			{
				return this._serialno;
			}
			set
			{
				this._serialno = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00002F40 File Offset: 0x00001140
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00002F37 File Offset: 0x00001137
		public DateTime? OpenTime
		{
			get
			{
				return this._opentime;
			}
			set
			{
				this._opentime = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00002F51 File Offset: 0x00001151
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00002F48 File Offset: 0x00001148
		public int IsAdmin
		{
			get
			{
				return this._isadmin;
			}
			set
			{
				this._isadmin = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00002F62 File Offset: 0x00001162
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00002F59 File Offset: 0x00001159
		public int UserType
		{
			get
			{
				return this._usertype;
			}
			set
			{
				this._usertype = value;
			}
		}

		// Token: 0x040000CA RID: 202
		private Guid _id;

		// Token: 0x040000CB RID: 203
		private int _columnid;

		// Token: 0x040000CC RID: 204
		private string _columnpath;

		// Token: 0x040000CD RID: 205
		private Guid _userid;

		// Token: 0x040000CE RID: 206
		private Guid _placeid;

		// Token: 0x040000CF RID: 207
		private string _serialno;

		// Token: 0x040000D0 RID: 208
		private DateTime? _opentime;

		// Token: 0x040000D1 RID: 209
		private int _isadmin;

		// Token: 0x040000D2 RID: 210
		private int _usertype;
	}
}
