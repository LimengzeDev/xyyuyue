using System;
using System.Collections.Concurrent;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000067 RID: 103
	internal class ThreadSafeStore<TKey, TValue>
	{
		// Token: 0x060005E0 RID: 1504 RVA: 0x00019935 File Offset: 0x00017B35
		public ThreadSafeStore(Func<TKey, TValue> creator)
		{
			ValidationUtils.ArgumentNotNull(creator, "creator");
			this._creator = creator;
			this._concurrentStore = new ConcurrentDictionary<TKey, TValue>();
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001995A File Offset: 0x00017B5A
		public TValue Get(TKey key)
		{
			return this._concurrentStore.GetOrAdd(key, this._creator);
		}

		// Token: 0x04000207 RID: 519
		private readonly ConcurrentDictionary<TKey, TValue> _concurrentStore;

		// Token: 0x04000208 RID: 520
		private readonly Func<TKey, TValue> _creator;
	}
}
