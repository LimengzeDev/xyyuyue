using System;

namespace YuYue.Model
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class xy_place
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000276 RID: 630 RVA: 0x000035BE File Offset: 0x000017BE
		// (set) Token: 0x06000275 RID: 629 RVA: 0x000035B5 File Offset: 0x000017B5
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

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000278 RID: 632 RVA: 0x000035CF File Offset: 0x000017CF
		// (set) Token: 0x06000277 RID: 631 RVA: 0x000035C6 File Offset: 0x000017C6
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

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600027A RID: 634 RVA: 0x000035E0 File Offset: 0x000017E0
		// (set) Token: 0x06000279 RID: 633 RVA: 0x000035D7 File Offset: 0x000017D7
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

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600027C RID: 636 RVA: 0x000035F1 File Offset: 0x000017F1
		// (set) Token: 0x0600027B RID: 635 RVA: 0x000035E8 File Offset: 0x000017E8
		public string Code
		{
			get
			{
				return this._code;
			}
			set
			{
				this._code = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00003602 File Offset: 0x00001802
		// (set) Token: 0x0600027D RID: 637 RVA: 0x000035F9 File Offset: 0x000017F9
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

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000280 RID: 640 RVA: 0x00003613 File Offset: 0x00001813
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000360A File Offset: 0x0000180A
		public string ShortName
		{
			get
			{
				return this._shortname;
			}
			set
			{
				this._shortname = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00003624 File Offset: 0x00001824
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000361B File Offset: 0x0000181B
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				this._location = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00003635 File Offset: 0x00001835
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000362C File Offset: 0x0000182C
		public string CategoryCode
		{
			get
			{
				return this._categorycode;
			}
			set
			{
				this._categorycode = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00003646 File Offset: 0x00001846
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000363D File Offset: 0x0000183D
		public int? MaxNum
		{
			get
			{
				return this._maxnum;
			}
			set
			{
				this._maxnum = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00003657 File Offset: 0x00001857
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000364E File Offset: 0x0000184E
		public int SortID
		{
			get
			{
				return this._sortid;
			}
			set
			{
				this._sortid = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00003668 File Offset: 0x00001868
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000365F File Offset: 0x0000185F
		public Guid ManageUserId
		{
			get
			{
				return this._manageuserid;
			}
			set
			{
				this._manageuserid = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600028C RID: 652 RVA: 0x00003679 File Offset: 0x00001879
		// (set) Token: 0x0600028B RID: 651 RVA: 0x00003670 File Offset: 0x00001870
		public string PlaceDesc
		{
			get
			{
				return this._placedesc;
			}
			set
			{
				this._placedesc = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0000368A File Offset: 0x0000188A
		// (set) Token: 0x0600028D RID: 653 RVA: 0x00003681 File Offset: 0x00001881
		public string ImgUrls
		{
			get
			{
				return this._imgurls;
			}
			set
			{
				this._imgurls = value;
			}
		}

		// Token: 0x0400012E RID: 302
		private Guid _id;

		// Token: 0x0400012F RID: 303
		private int? _columnid;

		// Token: 0x04000130 RID: 304
		private string _columnpath;

		// Token: 0x04000131 RID: 305
		private string _code;

		// Token: 0x04000132 RID: 306
		private string _name;

		// Token: 0x04000133 RID: 307
		private string _shortname;

		// Token: 0x04000134 RID: 308
		private string _location;

		// Token: 0x04000135 RID: 309
		private string _categorycode;

		// Token: 0x04000136 RID: 310
		private int? _maxnum;

		// Token: 0x04000137 RID: 311
		private int _sortid;

		// Token: 0x04000138 RID: 312
		private Guid _manageuserid;

		// Token: 0x04000139 RID: 313
		private string _placedesc;

		// Token: 0x0400013A RID: 314
		private string _imgurls;
	}
}
