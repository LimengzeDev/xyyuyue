using System;

namespace log4net.Config
{
	// Token: 0x02000047 RID: 71
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[Serializable]
	public class AliasRepositoryAttribute : Attribute
	{
		// Token: 0x0600026C RID: 620 RVA: 0x0000AD97 File Offset: 0x00008F97
		public AliasRepositoryAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000ADB4 File Offset: 0x00008FB4
		// (set) Token: 0x0600026E RID: 622 RVA: 0x0000ADCC File Offset: 0x00008FCC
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

		// Token: 0x04000142 RID: 322
		private string m_name = null;
	}
}
