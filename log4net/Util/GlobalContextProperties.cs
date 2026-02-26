using System;

namespace log4net.Util
{
	// Token: 0x020000F8 RID: 248
	public sealed class GlobalContextProperties : ContextPropertiesBase
	{
		// Token: 0x060006F0 RID: 1776 RVA: 0x0001BDF6 File Offset: 0x00019FF6
		internal GlobalContextProperties()
		{
		}

		// Token: 0x17000177 RID: 375
		public override object this[string key]
		{
			get
			{
				return this.m_readOnlyProperties[key];
			}
			set
			{
				lock (this.m_syncRoot)
				{
					PropertiesDictionary propertiesDictionary = new PropertiesDictionary(this.m_readOnlyProperties);
					propertiesDictionary[key] = value;
					this.m_readOnlyProperties = new ReadOnlyPropertiesDictionary(propertiesDictionary);
				}
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0001BEA8 File Offset: 0x0001A0A8
		public void Remove(string key)
		{
			lock (this.m_syncRoot)
			{
				if (this.m_readOnlyProperties.Contains(key))
				{
					PropertiesDictionary propertiesDictionary = new PropertiesDictionary(this.m_readOnlyProperties);
					propertiesDictionary.Remove(key);
					this.m_readOnlyProperties = new ReadOnlyPropertiesDictionary(propertiesDictionary);
				}
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0001BF28 File Offset: 0x0001A128
		public void Clear()
		{
			lock (this.m_syncRoot)
			{
				this.m_readOnlyProperties = new ReadOnlyPropertiesDictionary();
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0001BF7C File Offset: 0x0001A17C
		internal ReadOnlyPropertiesDictionary GetReadOnlyProperties()
		{
			return this.m_readOnlyProperties;
		}

		// Token: 0x040002AC RID: 684
		private volatile ReadOnlyPropertiesDictionary m_readOnlyProperties = new ReadOnlyPropertiesDictionary();

		// Token: 0x040002AD RID: 685
		private readonly object m_syncRoot = new object();
	}
}
