using System;

namespace YuYue.Model
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class xy_welcome_message
	{
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000398C File Offset: 0x00001B8C
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x00003983 File Offset: 0x00001B83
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

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000399D File Offset: 0x00001B9D
		// (set) Token: 0x060002EA RID: 746 RVA: 0x00003994 File Offset: 0x00001B94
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

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060002ED RID: 749 RVA: 0x000039AE File Offset: 0x00001BAE
		// (set) Token: 0x060002EC RID: 748 RVA: 0x000039A5 File Offset: 0x00001BA5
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

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060002EF RID: 751 RVA: 0x000039BF File Offset: 0x00001BBF
		// (set) Token: 0x060002EE RID: 750 RVA: 0x000039B6 File Offset: 0x00001BB6
		public string MessageContent
		{
			get
			{
				return this._messagecontent;
			}
			set
			{
				this._messagecontent = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x000039D0 File Offset: 0x00001BD0
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x000039C7 File Offset: 0x00001BC7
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

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x000039E1 File Offset: 0x00001BE1
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x000039D8 File Offset: 0x00001BD8
		public DateTime? StarTime
		{
			get
			{
				return this._startime;
			}
			set
			{
				this._startime = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x000039F2 File Offset: 0x00001BF2
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x000039E9 File Offset: 0x00001BE9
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

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00003A03 File Offset: 0x00001C03
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x000039FA File Offset: 0x00001BFA
		public int? Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00003A14 File Offset: 0x00001C14
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x00003A0B File Offset: 0x00001C0B
		public int? SendType
		{
			get
			{
				return this._sendtype;
			}
			set
			{
				this._sendtype = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060002FB RID: 763 RVA: 0x00003A25 File Offset: 0x00001C25
		// (set) Token: 0x060002FA RID: 762 RVA: 0x00003A1C File Offset: 0x00001C1C
		public string Ids
		{
			get
			{
				return this._ids;
			}
			set
			{
				this._ids = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00003A36 File Offset: 0x00001C36
		// (set) Token: 0x060002FC RID: 764 RVA: 0x00003A2D File Offset: 0x00001C2D
		public int? IsIndex
		{
			get
			{
				return this._isindex;
			}
			set
			{
				this._isindex = value;
			}
		}

		// Token: 0x04000164 RID: 356
		private Guid _id;

		// Token: 0x04000165 RID: 357
		private int? _columnid;

		// Token: 0x04000166 RID: 358
		private string _columnpath;

		// Token: 0x04000167 RID: 359
		private string _messagecontent;

		// Token: 0x04000168 RID: 360
		private int? _isenable;

		// Token: 0x04000169 RID: 361
		private DateTime? _startime;

		// Token: 0x0400016A RID: 362
		private DateTime? _endtime;

		// Token: 0x0400016B RID: 363
		private int? _type;

		// Token: 0x0400016C RID: 364
		private int? _sendtype;

		// Token: 0x0400016D RID: 365
		private string _ids;

		// Token: 0x0400016E RID: 366
		private int? _isindex;
	}
}
