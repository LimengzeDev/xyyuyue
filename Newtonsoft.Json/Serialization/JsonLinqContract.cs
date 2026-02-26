using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000088 RID: 136
	public class JsonLinqContract : JsonContract
	{
		// Token: 0x060006E7 RID: 1767 RVA: 0x0001D306 File Offset: 0x0001B506
		public JsonLinqContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.Linq;
		}
	}
}
