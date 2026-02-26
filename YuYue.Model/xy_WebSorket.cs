using System;

namespace YuYue.Model
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class xy_WebSorket
	{
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000391E File Offset: 0x00001B1E
		// (set) Token: 0x060002DB RID: 731 RVA: 0x00003915 File Offset: 0x00001B15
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

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000392F File Offset: 0x00001B2F
		// (set) Token: 0x060002DD RID: 733 RVA: 0x00003926 File Offset: 0x00001B26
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

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00003940 File Offset: 0x00001B40
		// (set) Token: 0x060002DF RID: 735 RVA: 0x00003937 File Offset: 0x00001B37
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

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00003951 File Offset: 0x00001B51
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x00003948 File Offset: 0x00001B48
		public string WebSorket
		{
			get
			{
				return this._websorket;
			}
			set
			{
				this._websorket = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00003962 File Offset: 0x00001B62
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x00003959 File Offset: 0x00001B59
		public int? Port
		{
			get
			{
				return this._port;
			}
			set
			{
				this._port = value;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00003973 File Offset: 0x00001B73
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x0000396A File Offset: 0x00001B6A
		public int? IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x0400015E RID: 350
		private Guid _id;

		// Token: 0x0400015F RID: 351
		private int? _columnid;

		// Token: 0x04000160 RID: 352
		private string _columnpath;

		// Token: 0x04000161 RID: 353
		private string _websorket;

		// Token: 0x04000162 RID: 354
		private int? _port;

		// Token: 0x04000163 RID: 355
		private int? _isenable;
	}
}
