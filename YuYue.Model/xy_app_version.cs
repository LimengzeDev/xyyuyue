using System;

namespace YuYue.Model
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class xy_app_version
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00002D43 File Offset: 0x00000F43
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00002D3A File Offset: 0x00000F3A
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

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00002D54 File Offset: 0x00000F54
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00002D4B File Offset: 0x00000F4B
		public string client
		{
			get
			{
				return this._client;
			}
			set
			{
				this._client = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00002D65 File Offset: 0x00000F65
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00002D5C File Offset: 0x00000F5C
		public string appid
		{
			get
			{
				return this._appid;
			}
			set
			{
				this._appid = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00002D76 File Offset: 0x00000F76
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00002D6D File Offset: 0x00000F6D
		public string version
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

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00002D87 File Offset: 0x00000F87
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00002D7E File Offset: 0x00000F7E
		public string title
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

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00002D98 File Offset: 0x00000F98
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00002D8F File Offset: 0x00000F8F
		public string note
		{
			get
			{
				return this._note;
			}
			set
			{
				this._note = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00002DA9 File Offset: 0x00000FA9
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00002DA0 File Offset: 0x00000FA0
		public string url
		{
			get
			{
				return this._url;
			}
			set
			{
				this._url = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00002DBA File Offset: 0x00000FBA
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00002DB1 File Offset: 0x00000FB1
		public DateTime? releaseTime
		{
			get
			{
				return this._releasetime;
			}
			set
			{
				this._releasetime = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00002DCB File Offset: 0x00000FCB
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00002DC2 File Offset: 0x00000FC2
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

		// Token: 0x040000B3 RID: 179
		private Guid _id;

		// Token: 0x040000B4 RID: 180
		private string _client;

		// Token: 0x040000B5 RID: 181
		private string _appid;

		// Token: 0x040000B6 RID: 182
		private string _version;

		// Token: 0x040000B7 RID: 183
		private string _title;

		// Token: 0x040000B8 RID: 184
		private string _note;

		// Token: 0x040000B9 RID: 185
		private string _url;

		// Token: 0x040000BA RID: 186
		private DateTime? _releasetime;

		// Token: 0x040000BB RID: 187
		private string _columnpath;
	}
}
