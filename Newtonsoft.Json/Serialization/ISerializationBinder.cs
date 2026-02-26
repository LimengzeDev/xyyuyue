using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000079 RID: 121
	public interface ISerializationBinder
	{
		// Token: 0x0600066D RID: 1645
		Type BindToType(string assemblyName, string typeName);

		// Token: 0x0600066E RID: 1646
		void BindToName(Type serializedType, out string assemblyName, out string typeName);
	}
}
