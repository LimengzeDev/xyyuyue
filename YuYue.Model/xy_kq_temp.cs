using System;

namespace YuYue.Model
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class xy_kq_temp
	{
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00002F7B File Offset: 0x0000117B
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00002F72 File Offset: 0x00001172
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

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00002F8C File Offset: 0x0000118C
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00002F83 File Offset: 0x00001183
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

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00002F9D File Offset: 0x0000119D
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00002F94 File Offset: 0x00001194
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

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00002FAE File Offset: 0x000011AE
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00002FA5 File Offset: 0x000011A5
		public string EventName
		{
			get
			{
				return this._eventname;
			}
			set
			{
				this._eventname = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00002FBF File Offset: 0x000011BF
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00002FB6 File Offset: 0x000011B6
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

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00002FD0 File Offset: 0x000011D0
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x00002FC7 File Offset: 0x000011C7
		public string PlaceIds
		{
			get
			{
				return this._placeids;
			}
			set
			{
				this._placeids = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00002FE1 File Offset: 0x000011E1
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x00002FD8 File Offset: 0x000011D8
		public DateTime? StaDate
		{
			get
			{
				return this._stadate;
			}
			set
			{
				this._stadate = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00002FF2 File Offset: 0x000011F2
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00002FE9 File Offset: 0x000011E9
		public DateTime? EndDate
		{
			get
			{
				return this._enddate;
			}
			set
			{
				this._enddate = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00003003 File Offset: 0x00001203
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x00002FFA File Offset: 0x000011FA
		public DateTime? StaTime
		{
			get
			{
				return this._statime;
			}
			set
			{
				this._statime = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00003014 File Offset: 0x00001214
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000300B File Offset: 0x0000120B
		public DateTime? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00003025 File Offset: 0x00001225
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0000301C File Offset: 0x0000121C
		public int? TempType
		{
			get
			{
				return this._temptype;
			}
			set
			{
				this._temptype = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00003036 File Offset: 0x00001236
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000302D File Offset: 0x0000122D
		public string WeekDays
		{
			get
			{
				return this._weekdays;
			}
			set
			{
				this._weekdays = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00003047 File Offset: 0x00001247
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000303E File Offset: 0x0000123E
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00003058 File Offset: 0x00001258
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x0000304F File Offset: 0x0000124F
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

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00003069 File Offset: 0x00001269
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00003060 File Offset: 0x00001260
		public int? TempStatus
		{
			get
			{
				return this._tempstatus;
			}
			set
			{
				this._tempstatus = value;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000307A File Offset: 0x0000127A
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x00003071 File Offset: 0x00001271
		public int? IsOpenness
		{
			get
			{
				return this._isopenness;
			}
			set
			{
				this._isopenness = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000308B File Offset: 0x0000128B
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x00003082 File Offset: 0x00001282
		public int? LimitNumber
		{
			get
			{
				return this._limitnumber;
			}
			set
			{
				this._limitnumber = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000309C File Offset: 0x0000129C
		// (set) Token: 0x060001DA RID: 474 RVA: 0x00003093 File Offset: 0x00001293
		public string ActivityType
		{
			get
			{
				return this._activitytype;
			}
			set
			{
				this._activitytype = value;
			}
		}

		// Token: 0x040000D3 RID: 211
		private Guid _id;

		// Token: 0x040000D4 RID: 212
		private int _columnid;

		// Token: 0x040000D5 RID: 213
		private string _columnpath;

		// Token: 0x040000D6 RID: 214
		private string _eventname;

		// Token: 0x040000D7 RID: 215
		private int _brandstype;

		// Token: 0x040000D8 RID: 216
		private string _placeids;

		// Token: 0x040000D9 RID: 217
		private DateTime? _stadate;

		// Token: 0x040000DA RID: 218
		private DateTime? _enddate;

		// Token: 0x040000DB RID: 219
		private DateTime? _statime;

		// Token: 0x040000DC RID: 220
		private DateTime? _endtime;

		// Token: 0x040000DD RID: 221
		private int? _temptype;

		// Token: 0x040000DE RID: 222
		private string _weekdays;

		// Token: 0x040000DF RID: 223
		private Guid _createuserid;

		// Token: 0x040000E0 RID: 224
		private DateTime? _createtime;

		// Token: 0x040000E1 RID: 225
		private int? _tempstatus;

		// Token: 0x040000E2 RID: 226
		private int? _isopenness;

		// Token: 0x040000E3 RID: 227
		private int? _limitnumber;

		// Token: 0x040000E4 RID: 228
		private string _activitytype;
	}
}
