using System;

namespace YuYue.Model
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class xy_scan
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00003831 File Offset: 0x00001A31
		// (set) Token: 0x060002BF RID: 703 RVA: 0x00003828 File Offset: 0x00001A28
		public Guid sid
		{
			get
			{
				return this._sid;
			}
			set
			{
				this._sid = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00003842 File Offset: 0x00001A42
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x00003839 File Offset: 0x00001A39
		public Guid user_id
		{
			get
			{
				return this._user_id;
			}
			set
			{
				this._user_id = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x00003853 File Offset: 0x00001A53
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000384A File Offset: 0x00001A4A
		public string token
		{
			get
			{
				return this._token;
			}
			set
			{
				this._token = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00003864 File Offset: 0x00001A64
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000385B File Offset: 0x00001A5B
		public string stype
		{
			get
			{
				return this._stype;
			}
			set
			{
				this._stype = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00003875 File Offset: 0x00001A75
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000386C File Offset: 0x00001A6C
		public DateTime? s_time
		{
			get
			{
				return this._s_time;
			}
			set
			{
				this._s_time = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00003886 File Offset: 0x00001A86
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000387D File Offset: 0x00001A7D
		public DateTime? c_time
		{
			get
			{
				return this._c_time;
			}
			set
			{
				this._c_time = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00003897 File Offset: 0x00001A97
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0000388E File Offset: 0x00001A8E
		public int? isok
		{
			get
			{
				return this._isok;
			}
			set
			{
				this._isok = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060002CE RID: 718 RVA: 0x000038A8 File Offset: 0x00001AA8
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000389F File Offset: 0x00001A9F
		public string memo
		{
			get
			{
				return this._memo;
			}
			set
			{
				this._memo = value;
			}
		}

		// Token: 0x04000151 RID: 337
		private Guid _sid;

		// Token: 0x04000152 RID: 338
		private Guid _user_id;

		// Token: 0x04000153 RID: 339
		private string _token;

		// Token: 0x04000154 RID: 340
		private string _stype;

		// Token: 0x04000155 RID: 341
		private DateTime? _s_time;

		// Token: 0x04000156 RID: 342
		private DateTime? _c_time;

		// Token: 0x04000157 RID: 343
		private int? _isok;

		// Token: 0x04000158 RID: 344
		private string _memo;
	}
}
