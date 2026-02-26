using System;

namespace YuYue.Model
{
	// Token: 0x02000020 RID: 32
	[Serializable]
	public class xy_Weather
	{
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x000038C1 File Offset: 0x00001AC1
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x000038B8 File Offset: 0x00001AB8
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

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x000038D2 File Offset: 0x00001AD2
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x000038C9 File Offset: 0x00001AC9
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

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x000038E3 File Offset: 0x00001AE3
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x000038DA File Offset: 0x00001ADA
		public DateTime? WeatherDate
		{
			get
			{
				return this._weatherdate;
			}
			set
			{
				this._weatherdate = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x000038F4 File Offset: 0x00001AF4
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x000038EB File Offset: 0x00001AEB
		public string DataJson
		{
			get
			{
				return this._datajson;
			}
			set
			{
				this._datajson = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x00003905 File Offset: 0x00001B05
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x000038FC File Offset: 0x00001AFC
		public DateTime? LastUpdateTime
		{
			get
			{
				return this._lastupdatetime;
			}
			set
			{
				this._lastupdatetime = value;
			}
		}

		// Token: 0x04000159 RID: 345
		private Guid _id;

		// Token: 0x0400015A RID: 346
		private int? _columnid;

		// Token: 0x0400015B RID: 347
		private DateTime? _weatherdate;

		// Token: 0x0400015C RID: 348
		private string _datajson;

		// Token: 0x0400015D RID: 349
		private DateTime? _lastupdatetime;
	}
}
