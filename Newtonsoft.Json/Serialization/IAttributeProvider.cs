using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000076 RID: 118
	public interface IAttributeProvider
	{
		// Token: 0x06000666 RID: 1638
		IList<Attribute> GetAttributes(bool inherit);

		// Token: 0x06000667 RID: 1639
		IList<Attribute> GetAttributes(Type attributeType, bool inherit);
	}
}
