using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000091 RID: 145
	public class JsonStringContract : JsonPrimitiveContract
	{
		// Token: 0x060007E8 RID: 2024 RVA: 0x000235B5 File Offset: 0x000217B5
		public JsonStringContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.String;
		}
	}
}
