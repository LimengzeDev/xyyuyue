using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000087 RID: 135
	public class JsonISerializableContract : JsonContainerContract
	{
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0001D2E5 File Offset: 0x0001B4E5
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x0001D2ED File Offset: 0x0001B4ED
		public ObjectConstructor<object> ISerializableCreator { get; set; }

		// Token: 0x060006E6 RID: 1766 RVA: 0x0001D2F6 File Offset: 0x0001B4F6
		public JsonISerializableContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.Serializable;
		}
	}
}
