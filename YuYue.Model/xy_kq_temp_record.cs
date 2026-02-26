using System;

namespace YuYue.Model
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class xy_kq_temp_record
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001DE RID: 478 RVA: 0x000030B5 File Offset: 0x000012B5
		// (set) Token: 0x060001DD RID: 477 RVA: 0x000030AC File Offset: 0x000012AC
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

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x000030C6 File Offset: 0x000012C6
		// (set) Token: 0x060001DF RID: 479 RVA: 0x000030BD File Offset: 0x000012BD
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

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x000030D7 File Offset: 0x000012D7
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x000030CE File Offset: 0x000012CE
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

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x000030E8 File Offset: 0x000012E8
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x000030DF File Offset: 0x000012DF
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

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x000030F9 File Offset: 0x000012F9
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x000030F0 File Offset: 0x000012F0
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

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000310A File Offset: 0x0000130A
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x00003101 File Offset: 0x00001301
		public DateTime? SignTime
		{
			get
			{
				return this._signtime;
			}
			set
			{
				this._signtime = value;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000311B File Offset: 0x0000131B
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x00003112 File Offset: 0x00001312
		public int Status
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

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060001EC RID: 492 RVA: 0x0000312C File Offset: 0x0000132C
		// (set) Token: 0x060001EB RID: 491 RVA: 0x00003123 File Offset: 0x00001323
		public int BrandsType
		{
			get
			{
				return this._brandstype;
			}
			set
			{
				this._brandstype = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001EE RID: 494 RVA: 0x0000313D File Offset: 0x0000133D
		// (set) Token: 0x060001ED RID: 493 RVA: 0x00003134 File Offset: 0x00001334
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

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000314E File Offset: 0x0000134E
		// (set) Token: 0x060001EF RID: 495 RVA: 0x00003145 File Offset: 0x00001345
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

		// Token: 0x040000E5 RID: 229
		private Guid _id;

		// Token: 0x040000E6 RID: 230
		private int _columnid;

		// Token: 0x040000E7 RID: 231
		private string _columnpath;

		// Token: 0x040000E8 RID: 232
		private Guid _atteid;

		// Token: 0x040000E9 RID: 233
		private Guid _userid;

		// Token: 0x040000EA RID: 234
		private DateTime? _signtime;

		// Token: 0x040000EB RID: 235
		private int _status;

		// Token: 0x040000EC RID: 236
		private int _brandstype;

		// Token: 0x040000ED RID: 237
		private Guid _placeid;

		// Token: 0x040000EE RID: 238
		private int _usertype;
	}
}
