using System;

namespace YuYue.Model
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class xy_kq_temp_user
	{
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00003167 File Offset: 0x00001367
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000315E File Offset: 0x0000135E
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

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x00003178 File Offset: 0x00001378
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000316F File Offset: 0x0000136F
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

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00003189 File Offset: 0x00001389
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x00003180 File Offset: 0x00001380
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

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000319A File Offset: 0x0000139A
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x00003191 File Offset: 0x00001391
		public Guid AtteId
		{
			get
			{
				return this._atteid;
			}
			set
			{
				this._atteid = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001FB RID: 507 RVA: 0x000031AB File Offset: 0x000013AB
		// (set) Token: 0x060001FA RID: 506 RVA: 0x000031A2 File Offset: 0x000013A2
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

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060001FD RID: 509 RVA: 0x000031BC File Offset: 0x000013BC
		// (set) Token: 0x060001FC RID: 508 RVA: 0x000031B3 File Offset: 0x000013B3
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

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060001FF RID: 511 RVA: 0x000031CD File Offset: 0x000013CD
		// (set) Token: 0x060001FE RID: 510 RVA: 0x000031C4 File Offset: 0x000013C4
		public string CName
		{
			get
			{
				return this._cname;
			}
			set
			{
				this._cname = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000201 RID: 513 RVA: 0x000031DE File Offset: 0x000013DE
		// (set) Token: 0x06000200 RID: 512 RVA: 0x000031D5 File Offset: 0x000013D5
		public string MobilePhone
		{
			get
			{
				return this._mobilephone;
			}
			set
			{
				this._mobilephone = value;
			}
		}

		// Token: 0x040000EF RID: 239
		private Guid _id;

		// Token: 0x040000F0 RID: 240
		private int _columnid;

		// Token: 0x040000F1 RID: 241
		private string _columnpath;

		// Token: 0x040000F2 RID: 242
		private Guid _atteid;

		// Token: 0x040000F3 RID: 243
		private Guid _userid;

		// Token: 0x040000F4 RID: 244
		private int _usertype;

		// Token: 0x040000F5 RID: 245
		private string _cname;

		// Token: 0x040000F6 RID: 246
		private string _mobilephone;
	}
}
