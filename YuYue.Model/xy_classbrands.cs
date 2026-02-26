using System;

namespace YuYue.Model
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class xy_classbrands
	{
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00002DE4 File Offset: 0x00000FE4
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00002DDB File Offset: 0x00000FDB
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

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00002DF5 File Offset: 0x00000FF5
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00002DEC File Offset: 0x00000FEC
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

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00002E06 File Offset: 0x00001006
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00002DFD File Offset: 0x00000FFD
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

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00002E17 File Offset: 0x00001017
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00002E0E File Offset: 0x0000100E
		public string SeriaNo
		{
			get
			{
				return this._seriano;
			}
			set
			{
				this._seriano = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00002E28 File Offset: 0x00001028
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00002E1F File Offset: 0x0000101F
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

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00002E39 File Offset: 0x00001039
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00002E30 File Offset: 0x00001030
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

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00002E4A File Offset: 0x0000104A
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00002E41 File Offset: 0x00001041
		public string Version
		{
			get
			{
				return this._version;
			}
			set
			{
				this._version = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00002E5B File Offset: 0x0000105B
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00002E52 File Offset: 0x00001052
		public int? BrandsType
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00002E6C File Offset: 0x0000106C
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00002E63 File Offset: 0x00001063
		public DateTime? LastOpenTime
		{
			get
			{
				return this._lastopentime;
			}
			set
			{
				this._lastopentime = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00002E7D File Offset: 0x0000107D
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00002E74 File Offset: 0x00001074
		public int? IsOnline
		{
			get
			{
				return this._isonline;
			}
			set
			{
				this._isonline = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00002E8E File Offset: 0x0000108E
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00002E85 File Offset: 0x00001085
		public decimal? OnlineTime
		{
			get
			{
				return this._onlinetime;
			}
			set
			{
				this._onlinetime = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00002E9F File Offset: 0x0000109F
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00002E96 File Offset: 0x00001096
		public Guid PlaceId
		{
			get
			{
				return this._placeid;
			}
			set
			{
				this._placeid = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00002EB0 File Offset: 0x000010B0
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00002EA7 File Offset: 0x000010A7
		public int? IsTest
		{
			get
			{
				return this._istest;
			}
			set
			{
				this._istest = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00002EC1 File Offset: 0x000010C1
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00002EB8 File Offset: 0x000010B8
		public string FaceModelVersion
		{
			get
			{
				return this._facemodelversion;
			}
			set
			{
				this._facemodelversion = value;
			}
		}

		// Token: 0x040000BC RID: 188
		private Guid _id;

		// Token: 0x040000BD RID: 189
		private int? _columnid;

		// Token: 0x040000BE RID: 190
		private string _columnpath;

		// Token: 0x040000BF RID: 191
		private string _seriano;

		// Token: 0x040000C0 RID: 192
		private string _name;

		// Token: 0x040000C1 RID: 193
		private DateTime? _lastedittime;

		// Token: 0x040000C2 RID: 194
		private string _version;

		// Token: 0x040000C3 RID: 195
		private int? _brandstype;

		// Token: 0x040000C4 RID: 196
		private DateTime? _lastopentime;

		// Token: 0x040000C5 RID: 197
		private int? _isonline;

		// Token: 0x040000C6 RID: 198
		private decimal? _onlinetime;

		// Token: 0x040000C7 RID: 199
		private Guid _placeid;

		// Token: 0x040000C8 RID: 200
		private int? _istest;

		// Token: 0x040000C9 RID: 201
		private string _facemodelversion;
	}
}
