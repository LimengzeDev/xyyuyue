using System;
using System.Web;
using System.Web.Caching;

namespace YuYue.Common
{
	// Token: 0x02000002 RID: 2
	public class CacheHelper
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static void Insert(string key, object obj)
		{
			HttpContext.Current.Cache.Insert(key, obj);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002063 File Offset: 0x00000263
		public static void Remove(string key)
		{
			HttpContext.Current.Cache.Remove(key);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002078 File Offset: 0x00000278
		public static void Insert(string key, object obj, string fileName)
		{
			CacheDependency dep = new CacheDependency(fileName);
			HttpContext.Current.Cache.Insert(key, obj, dep);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000209E File Offset: 0x0000029E
		public static void Insert(string key, object obj, int expires)
		{
			HttpContext.Current.Cache.Insert(key, obj, null, Cache.NoAbsoluteExpiration, new TimeSpan(0, expires, 0));
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020BF File Offset: 0x000002BF
		public static object Get(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}
			return HttpContext.Current.Cache.Get(key);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020DC File Offset: 0x000002DC
		public static T Get<T>(string key)
		{
			object obj = CacheHelper.Get(key);
			if (obj != null)
			{
				return (T)((object)obj);
			}
			return default(T);
		}
	}
}
