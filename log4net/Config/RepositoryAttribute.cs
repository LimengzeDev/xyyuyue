using System;

namespace log4net.Config
{
	// Token: 0x0200004B RID: 75
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public class RepositoryAttribute : Attribute
	{
		// Token: 0x0600027C RID: 636 RVA: 0x0000B077 File Offset: 0x00009277
		public RepositoryAttribute()
		{
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000B090 File Offset: 0x00009290
		public RepositoryAttribute(string name)
		{
			this.m_name = name;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000B0B0 File Offset: 0x000092B0
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000B0C8 File Offset: 0x000092C8
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000B0D4 File Offset: 0x000092D4
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000B0EC File Offset: 0x000092EC
		public Type RepositoryType
		{
			get
			{
				return this.m_repositoryType;
			}
			set
			{
				this.m_repositoryType = value;
			}
		}

		// Token: 0x04000145 RID: 325
		private string m_name = null;

		// Token: 0x04000146 RID: 326
		private Type m_repositoryType = null;
	}
}
