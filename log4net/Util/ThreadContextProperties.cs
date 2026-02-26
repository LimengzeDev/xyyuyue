using System;

namespace log4net.Util
{
	// Token: 0x02000111 RID: 273
	public sealed class ThreadContextProperties : ContextPropertiesBase
	{
		// Token: 0x06000802 RID: 2050 RVA: 0x0001FF0D File Offset: 0x0001E10D
		internal ThreadContextProperties()
		{
		}

		// Token: 0x170001B4 RID: 436
		public override object this[string key]
		{
			get
			{
				object result;
				if (ThreadContextProperties._dictionary != null)
				{
					result = ThreadContextProperties._dictionary[key];
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				this.GetProperties(true)[key] = value;
			}
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0001FF58 File Offset: 0x0001E158
		public void Remove(string key)
		{
			if (ThreadContextProperties._dictionary != null)
			{
				ThreadContextProperties._dictionary.Remove(key);
			}
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0001FF80 File Offset: 0x0001E180
		public string[] GetKeys()
		{
			string[] result;
			if (ThreadContextProperties._dictionary != null)
			{
				result = ThreadContextProperties._dictionary.GetKeys();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0001FFB0 File Offset: 0x0001E1B0
		public void Clear()
		{
			if (ThreadContextProperties._dictionary != null)
			{
				ThreadContextProperties._dictionary.Clear();
			}
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0001FFD8 File Offset: 0x0001E1D8
		internal PropertiesDictionary GetProperties(bool create)
		{
			if (ThreadContextProperties._dictionary == null && create)
			{
				ThreadContextProperties._dictionary = new PropertiesDictionary();
			}
			return ThreadContextProperties._dictionary;
		}

		// Token: 0x040002F0 RID: 752
		[ThreadStatic]
		private static PropertiesDictionary _dictionary;
	}
}
