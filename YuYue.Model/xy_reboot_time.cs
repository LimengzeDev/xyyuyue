using System;

namespace YuYue.Model
{
	// Token: 0x0200001E RID: 30
	[Serializable]
	public class xy_reboot_time
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x000037D4 File Offset: 0x000019D4
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x000037CB File Offset: 0x000019CB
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

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x000037E5 File Offset: 0x000019E5
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x000037DC File Offset: 0x000019DC
		public Guid RuleId
		{
			get
			{
				return this._ruleid;
			}
			set
			{
				this._ruleid = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x000037F6 File Offset: 0x000019F6
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x000037ED File Offset: 0x000019ED
		public int? WeekId
		{
			get
			{
				return this._weekid;
			}
			set
			{
				this._weekid = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00003807 File Offset: 0x00001A07
		// (set) Token: 0x060002BA RID: 698 RVA: 0x000037FE File Offset: 0x000019FE
		public DateTime? BootTime
		{
			get
			{
				return this._boottime;
			}
			set
			{
				this._boottime = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060002BD RID: 701 RVA: 0x00003818 File Offset: 0x00001A18
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0000380F File Offset: 0x00001A0F
		public DateTime? OffTime
		{
			get
			{
				return this._offtime;
			}
			set
			{
				this._offtime = value;
			}
		}

		// Token: 0x0400014C RID: 332
		private Guid _id;

		// Token: 0x0400014D RID: 333
		private Guid _ruleid;

		// Token: 0x0400014E RID: 334
		private int? _weekid;

		// Token: 0x0400014F RID: 335
		private DateTime? _boottime;

		// Token: 0x04000150 RID: 336
		private DateTime? _offtime;
	}
}
