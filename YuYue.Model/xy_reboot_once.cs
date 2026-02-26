using System;

namespace YuYue.Model
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public class xy_reboot_once
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000291 RID: 657 RVA: 0x000036A3 File Offset: 0x000018A3
		// (set) Token: 0x06000290 RID: 656 RVA: 0x0000369A File Offset: 0x0000189A
		public Guid id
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

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000293 RID: 659 RVA: 0x000036B4 File Offset: 0x000018B4
		// (set) Token: 0x06000292 RID: 658 RVA: 0x000036AB File Offset: 0x000018AB
		public int? ColumnID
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

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000295 RID: 661 RVA: 0x000036C5 File Offset: 0x000018C5
		// (set) Token: 0x06000294 RID: 660 RVA: 0x000036BC File Offset: 0x000018BC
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

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000297 RID: 663 RVA: 0x000036D6 File Offset: 0x000018D6
		// (set) Token: 0x06000296 RID: 662 RVA: 0x000036CD File Offset: 0x000018CD
		public string RuleName
		{
			get
			{
				return this._rulename;
			}
			set
			{
				this._rulename = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000299 RID: 665 RVA: 0x000036E7 File Offset: 0x000018E7
		// (set) Token: 0x06000298 RID: 664 RVA: 0x000036DE File Offset: 0x000018DE
		public DateTime? BeginDate
		{
			get
			{
				return this._begindate;
			}
			set
			{
				this._begindate = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600029B RID: 667 RVA: 0x000036F8 File Offset: 0x000018F8
		// (set) Token: 0x0600029A RID: 666 RVA: 0x000036EF File Offset: 0x000018EF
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

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600029D RID: 669 RVA: 0x00003709 File Offset: 0x00001909
		// (set) Token: 0x0600029C RID: 668 RVA: 0x00003700 File Offset: 0x00001900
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

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000371A File Offset: 0x0000191A
		// (set) Token: 0x0600029E RID: 670 RVA: 0x00003711 File Offset: 0x00001911
		public DateTime? LastEditTime
		{
			get
			{
				return this._lastedittime;
			}
			set
			{
				this._lastedittime = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000372B File Offset: 0x0000192B
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x00003722 File Offset: 0x00001922
		public Guid LastEditor
		{
			get
			{
				return this._lasteditor;
			}
			set
			{
				this._lasteditor = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000373C File Offset: 0x0000193C
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x00003733 File Offset: 0x00001933
		public int? OnceType
		{
			get
			{
				return this._oncetype;
			}
			set
			{
				this._oncetype = value;
			}
		}

		// Token: 0x0400013B RID: 315
		private Guid _id;

		// Token: 0x0400013C RID: 316
		private int? _columnid;

		// Token: 0x0400013D RID: 317
		private string _columnpath;

		// Token: 0x0400013E RID: 318
		private string _rulename;

		// Token: 0x0400013F RID: 319
		private DateTime? _begindate;

		// Token: 0x04000140 RID: 320
		private DateTime? _enddate;

		// Token: 0x04000141 RID: 321
		private string _ids;

		// Token: 0x04000142 RID: 322
		private DateTime? _lastedittime;

		// Token: 0x04000143 RID: 323
		private Guid _lasteditor;

		// Token: 0x04000144 RID: 324
		private int? _oncetype;
	}
}
