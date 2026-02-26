using System;

namespace log4net
{
	// Token: 0x0200011E RID: 286
	public sealed class MDC
	{
		// Token: 0x06000861 RID: 2145 RVA: 0x00020D2C File Offset: 0x0001EF2C
		private MDC()
		{
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00020D38 File Offset: 0x0001EF38
		public static string Get(string key)
		{
			object obj = ThreadContext.Properties[key];
			string result;
			if (obj == null)
			{
				result = null;
			}
			else
			{
				result = obj.ToString();
			}
			return result;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00020D6C File Offset: 0x0001EF6C
		public static void Set(string key, string value)
		{
			ThreadContext.Properties[key] = value;
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00020D7C File Offset: 0x0001EF7C
		public static void Remove(string key)
		{
			ThreadContext.Properties.Remove(key);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00020D8B File Offset: 0x0001EF8B
		public static void Clear()
		{
			ThreadContext.Properties.Clear();
		}
	}
}
