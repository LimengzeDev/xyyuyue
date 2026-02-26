using System;

namespace log4net.Util
{
	// Token: 0x020000F0 RID: 240
	public sealed class ConverterInfo
	{
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0001B20C File Offset: 0x0001940C
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x0001B224 File Offset: 0x00019424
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

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x0001B230 File Offset: 0x00019430
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x0001B248 File Offset: 0x00019448
		public Type Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0001B252 File Offset: 0x00019452
		public void AddProperty(PropertyEntry entry)
		{
			this.properties[entry.Key] = entry.Value;
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0001B270 File Offset: 0x00019470
		public PropertiesDictionary Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x0400029B RID: 667
		private string m_name;

		// Token: 0x0400029C RID: 668
		private Type m_type;

		// Token: 0x0400029D RID: 669
		private readonly PropertiesDictionary properties = new PropertiesDictionary();
	}
}
