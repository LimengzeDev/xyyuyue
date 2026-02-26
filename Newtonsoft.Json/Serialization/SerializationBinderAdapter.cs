using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000099 RID: 153
	internal class SerializationBinderAdapter : ISerializationBinder
	{
		// Token: 0x0600081A RID: 2074 RVA: 0x00023E8C File Offset: 0x0002208C
		public SerializationBinderAdapter(SerializationBinder serializationBinder)
		{
			this.SerializationBinder = serializationBinder;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00023E9B File Offset: 0x0002209B
		public Type BindToType(string assemblyName, string typeName)
		{
			return this.SerializationBinder.BindToType(assemblyName, typeName);
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00023EAA File Offset: 0x000220AA
		public void BindToName(Type serializedType, out string assemblyName, out string typeName)
		{
			this.SerializationBinder.BindToName(serializedType, out assemblyName, out typeName);
		}

		// Token: 0x040002C3 RID: 707
		public readonly SerializationBinder SerializationBinder;
	}
}
