using System;
using System.Collections;
using System.Web;
using System.Web.Caching;

namespace YuYue.Common
{
	// Token: 0x02000006 RID: 6
	public class DataCache
	{
		// Token: 0x06000015 RID: 21 RVA: 0x000023E0 File Offset: 0x000005E0
		public static object GetCache(string CacheKey)
		{
			return HttpRuntime.Cache[CacheKey];
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000023ED File Offset: 0x000005ED
		public static void SetCache(string CacheKey, object objObject)
		{
			HttpRuntime.Cache.Insert(CacheKey, objObject);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000023FB File Offset: 0x000005FB
		public static void SetCache(string CacheKey, object objObject, DateTime absoluteExpiration, TimeSpan slidingExpiration)
		{
			HttpRuntime.Cache.Insert(CacheKey, objObject, null, absoluteExpiration, slidingExpiration);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000240C File Offset: 0x0000060C
		public static object Get(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}
			return HttpContext.Current.Cache.Get(key);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002428 File Offset: 0x00000628
		public static T Get<T>(string key)
		{
			object obj = DataCache.Get(key);
			if (obj != null)
			{
				return (T)((object)obj);
			}
			return default(T);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000244F File Offset: 0x0000064F
		public static int GetAllCacheCount()
		{
			return HttpContext.Current.Cache.Count;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002460 File Offset: 0x00000660
		public static void RemoveAllCache()
		{
			Cache _cache = HttpContext.Current.Cache;
			IDictionaryEnumerator CacheEnum = _cache.GetEnumerator();
			while (CacheEnum.MoveNext())
			{
				_cache.Remove(CacheEnum.Key.ToString());
			}
		}
	}
}
