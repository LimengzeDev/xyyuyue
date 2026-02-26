using System;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace log4net.Util
{
	// Token: 0x020000FB RID: 251
	public sealed class LogicalThreadContextProperties : ContextPropertiesBase
	{
		// Token: 0x06000728 RID: 1832 RVA: 0x0001CF62 File Offset: 0x0001B162
		internal LogicalThreadContextProperties()
		{
		}

		// Token: 0x17000178 RID: 376
		public override object this[string key]
		{
			get
			{
				PropertiesDictionary properties = this.GetProperties(false);
				object result;
				if (properties != null)
				{
					result = properties[key];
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

		// Token: 0x0600072B RID: 1835 RVA: 0x0001CFB4 File Offset: 0x0001B1B4
		public void Remove(string key)
		{
			PropertiesDictionary properties = this.GetProperties(false);
			if (properties != null)
			{
				properties.Remove(key);
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0001CFDC File Offset: 0x0001B1DC
		public void Clear()
		{
			PropertiesDictionary properties = this.GetProperties(false);
			if (properties != null)
			{
				properties.Clear();
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0001D004 File Offset: 0x0001B204
		internal PropertiesDictionary GetProperties(bool create)
		{
			if (!this.m_disabled)
			{
				try
				{
					PropertiesDictionary propertiesDictionary = LogicalThreadContextProperties.GetCallContextData();
					if (propertiesDictionary == null && create)
					{
						propertiesDictionary = new PropertiesDictionary();
						LogicalThreadContextProperties.SetCallContextData(propertiesDictionary);
					}
					return propertiesDictionary;
				}
				catch (SecurityException exception)
				{
					this.m_disabled = true;
					LogLog.Warn(LogicalThreadContextProperties.declaringType, "SecurityException while accessing CallContext. Disabling LogicalThreadContextProperties", exception);
				}
			}
			PropertiesDictionary result;
			if (create)
			{
				result = new PropertiesDictionary();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0001D08C File Offset: 0x0001B28C
		[SecuritySafeCritical]
		private static PropertiesDictionary GetCallContextData()
		{
			return CallContext.LogicalGetData("log4net.Util.LogicalThreadContextProperties") as PropertiesDictionary;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0001D0AD File Offset: 0x0001B2AD
		[SecuritySafeCritical]
		private static void SetCallContextData(PropertiesDictionary properties)
		{
			CallContext.LogicalSetData("log4net.Util.LogicalThreadContextProperties", properties);
		}

		// Token: 0x040002B1 RID: 689
		private const string c_SlotName = "log4net.Util.LogicalThreadContextProperties";

		// Token: 0x040002B2 RID: 690
		private bool m_disabled = false;

		// Token: 0x040002B3 RID: 691
		private static readonly Type declaringType = typeof(LogicalThreadContextProperties);
	}
}
