using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000077 RID: 119
	public interface IContractResolver
	{
		// Token: 0x06000668 RID: 1640
		JsonContract ResolveContract(Type type);
	}
}
