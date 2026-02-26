using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200006A RID: 106
	internal static class CachedAttributeGetter<T> where T : Attribute
	{
		// Token: 0x060005F5 RID: 1525 RVA: 0x00019AF0 File Offset: 0x00017CF0
		public static T GetAttribute(object type)
		{
			return CachedAttributeGetter<T>.TypeAttributeCache.Get(type);
		}

		// Token: 0x04000209 RID: 521
		private static readonly ThreadSafeStore<object, T> TypeAttributeCache = new ThreadSafeStore<object, T>(new Func<object, T>(JsonTypeReflector.GetAttribute<T>));
	}
}
