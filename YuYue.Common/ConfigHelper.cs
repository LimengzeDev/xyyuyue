using System;
using System.Configuration;

namespace YuYue.Common
{
	// Token: 0x02000005 RID: 5
	public sealed class ConfigHelper
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002288 File Offset: 0x00000488
		public static string GetConfigString(string key)
		{
			string result;
			try
			{
				string CacheKey = "AppSettings-" + key;
				object objModel = DataCache.GetCache(CacheKey);
				if (objModel == null)
				{
					objModel = ConfigurationManager.AppSettings[key];
					if (objModel != null)
					{
						DataCache.SetCache(CacheKey, objModel, DateTime.Now.AddMinutes(180.0), TimeSpan.Zero);
					}
				}
				result = objModel.ToString();
			}
			catch
			{
				throw new Exception("AppSettings配置不存在");
			}
			return result;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002304 File Offset: 0x00000504
		public static bool GetConfigBool(string key)
		{
			bool result = false;
			string cfgVal = ConfigHelper.GetConfigString(key);
			if (cfgVal != null && string.Empty != cfgVal)
			{
				try
				{
					result = bool.Parse(cfgVal);
				}
				catch (FormatException)
				{
				}
			}
			return result;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002348 File Offset: 0x00000548
		public static decimal GetConfigDecimal(string key)
		{
			decimal result = 0m;
			string cfgVal = ConfigHelper.GetConfigString(key);
			if (cfgVal != null && string.Empty != cfgVal)
			{
				try
				{
					result = decimal.Parse(cfgVal);
				}
				catch (FormatException)
				{
				}
			}
			return result;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002394 File Offset: 0x00000594
		public static int GetConfigInt(string key)
		{
			int result = 0;
			string cfgVal = ConfigHelper.GetConfigString(key);
			if (cfgVal != null && string.Empty != cfgVal)
			{
				try
				{
					result = int.Parse(cfgVal);
				}
				catch (FormatException)
				{
				}
			}
			return result;
		}
	}
}
