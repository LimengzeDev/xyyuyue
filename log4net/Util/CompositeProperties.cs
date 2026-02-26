using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000EE RID: 238
	public sealed class CompositeProperties
	{
		// Token: 0x0600069C RID: 1692 RVA: 0x0001B02C File Offset: 0x0001922C
		internal CompositeProperties()
		{
		}

		// Token: 0x17000158 RID: 344
		public object this[string key]
		{
			get
			{
				object result;
				if (this.m_flattened != null)
				{
					result = this.m_flattened[key];
				}
				else
				{
					foreach (object obj in this.m_nestedProperties)
					{
						ReadOnlyPropertiesDictionary readOnlyPropertiesDictionary = (ReadOnlyPropertiesDictionary)obj;
						if (readOnlyPropertiesDictionary.Contains(key))
						{
							return readOnlyPropertiesDictionary[key];
						}
					}
					result = null;
				}
				return result;
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0001B0EC File Offset: 0x000192EC
		public void Add(ReadOnlyPropertiesDictionary properties)
		{
			this.m_flattened = null;
			this.m_nestedProperties.Add(properties);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0001B104 File Offset: 0x00019304
		public PropertiesDictionary Flatten()
		{
			if (this.m_flattened == null)
			{
				this.m_flattened = new PropertiesDictionary();
				int num = this.m_nestedProperties.Count;
				while (--num >= 0)
				{
					ReadOnlyPropertiesDictionary readOnlyPropertiesDictionary = (ReadOnlyPropertiesDictionary)this.m_nestedProperties[num];
					foreach (object obj in ((IEnumerable)readOnlyPropertiesDictionary))
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						this.m_flattened[(string)dictionaryEntry.Key] = dictionaryEntry.Value;
					}
				}
			}
			return this.m_flattened;
		}

		// Token: 0x04000299 RID: 665
		private PropertiesDictionary m_flattened = null;

		// Token: 0x0400029A RID: 666
		private ArrayList m_nestedProperties = new ArrayList();
	}
}
