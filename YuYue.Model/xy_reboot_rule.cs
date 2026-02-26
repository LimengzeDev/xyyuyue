using System;

namespace YuYue.Model
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	public class xy_reboot_rule
	{
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x00003755 File Offset: 0x00001955
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000374C File Offset: 0x0000194C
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

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x00003766 File Offset: 0x00001966
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000375D File Offset: 0x0000195D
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

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00003777 File Offset: 0x00001977
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000376E File Offset: 0x0000196E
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

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00003788 File Offset: 0x00001988
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000377F File Offset: 0x0000197F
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00003799 File Offset: 0x00001999
		// (set) Token: 0x060002AD RID: 685 RVA: 0x00003790 File Offset: 0x00001990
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

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x000037AA File Offset: 0x000019AA
		// (set) Token: 0x060002AF RID: 687 RVA: 0x000037A1 File Offset: 0x000019A1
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

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x000037BB File Offset: 0x000019BB
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x000037B2 File Offset: 0x000019B2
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

		// Token: 0x04000145 RID: 325
		private Guid _id;

		// Token: 0x04000146 RID: 326
		private int? _columnid;

		// Token: 0x04000147 RID: 327
		private string _columnpath;

		// Token: 0x04000148 RID: 328
		private string _rulename;

		// Token: 0x04000149 RID: 329
		private string _ids;

		// Token: 0x0400014A RID: 330
		private DateTime? _lastedittime;

		// Token: 0x0400014B RID: 331
		private Guid _lasteditor;
	}
}
