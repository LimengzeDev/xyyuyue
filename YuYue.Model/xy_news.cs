using System;

namespace YuYue.Model
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public class xy_news
	{
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600025B RID: 603 RVA: 0x000034D9 File Offset: 0x000016D9
		// (set) Token: 0x0600025A RID: 602 RVA: 0x000034D0 File Offset: 0x000016D0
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

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600025D RID: 605 RVA: 0x000034EA File Offset: 0x000016EA
		// (set) Token: 0x0600025C RID: 604 RVA: 0x000034E1 File Offset: 0x000016E1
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

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600025F RID: 607 RVA: 0x000034FB File Offset: 0x000016FB
		// (set) Token: 0x0600025E RID: 606 RVA: 0x000034F2 File Offset: 0x000016F2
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

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000350C File Offset: 0x0000170C
		// (set) Token: 0x06000260 RID: 608 RVA: 0x00003503 File Offset: 0x00001703
		public int CategoryId
		{
			get
			{
				return this._categoryid;
			}
			set
			{
				this._categoryid = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000351D File Offset: 0x0000171D
		// (set) Token: 0x06000262 RID: 610 RVA: 0x00003514 File Offset: 0x00001714
		public string ImgUrl
		{
			get
			{
				return this._imgurl;
			}
			set
			{
				this._imgurl = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000352E File Offset: 0x0000172E
		// (set) Token: 0x06000264 RID: 612 RVA: 0x00003525 File Offset: 0x00001725
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000353F File Offset: 0x0000173F
		// (set) Token: 0x06000266 RID: 614 RVA: 0x00003536 File Offset: 0x00001736
		public string ZhaiYao
		{
			get
			{
				return this._zhaiyao;
			}
			set
			{
				this._zhaiyao = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000269 RID: 617 RVA: 0x00003550 File Offset: 0x00001750
		// (set) Token: 0x06000268 RID: 616 RVA: 0x00003547 File Offset: 0x00001747
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00003561 File Offset: 0x00001761
		// (set) Token: 0x0600026A RID: 618 RVA: 0x00003558 File Offset: 0x00001758
		public Guid Author
		{
			get
			{
				return this._author;
			}
			set
			{
				this._author = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00003572 File Offset: 0x00001772
		// (set) Token: 0x0600026C RID: 620 RVA: 0x00003569 File Offset: 0x00001769
		public DateTime AddTime
		{
			get
			{
				return this._addtime;
			}
			set
			{
				this._addtime = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00003583 File Offset: 0x00001783
		// (set) Token: 0x0600026E RID: 622 RVA: 0x0000357A File Offset: 0x0000177A
		public Guid UpdateUser
		{
			get
			{
				return this._updateuser;
			}
			set
			{
				this._updateuser = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00003594 File Offset: 0x00001794
		// (set) Token: 0x06000270 RID: 624 RVA: 0x0000358B File Offset: 0x0000178B
		public DateTime? UpdateTime
		{
			get
			{
				return this._updatetime;
			}
			set
			{
				this._updatetime = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000273 RID: 627 RVA: 0x000035A5 File Offset: 0x000017A5
		// (set) Token: 0x06000272 RID: 626 RVA: 0x0000359C File Offset: 0x0000179C
		public int Sort
		{
			get
			{
				return this._sort;
			}
			set
			{
				this._sort = value;
			}
		}

		// Token: 0x04000121 RID: 289
		private Guid _id;

		// Token: 0x04000122 RID: 290
		private int _columnid;

		// Token: 0x04000123 RID: 291
		private string _columnpath;

		// Token: 0x04000124 RID: 292
		private int _categoryid;

		// Token: 0x04000125 RID: 293
		private string _imgurl;

		// Token: 0x04000126 RID: 294
		private string _title;

		// Token: 0x04000127 RID: 295
		private string _zhaiyao;

		// Token: 0x04000128 RID: 296
		private string _content;

		// Token: 0x04000129 RID: 297
		private Guid _author;

		// Token: 0x0400012A RID: 298
		private DateTime _addtime;

		// Token: 0x0400012B RID: 299
		private Guid _updateuser;

		// Token: 0x0400012C RID: 300
		private DateTime? _updatetime;

		// Token: 0x0400012D RID: 301
		private int _sort;
	}
}
