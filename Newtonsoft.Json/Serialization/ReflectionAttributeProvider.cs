using System;
using System.Collections.Generic;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000097 RID: 151
	public class ReflectionAttributeProvider : IAttributeProvider
	{
		// Token: 0x06000814 RID: 2068 RVA: 0x00023D5B File Offset: 0x00021F5B
		public ReflectionAttributeProvider(object attributeProvider)
		{
			ValidationUtils.ArgumentNotNull(attributeProvider, "attributeProvider");
			this._attributeProvider = attributeProvider;
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00023D75 File Offset: 0x00021F75
		public IList<Attribute> GetAttributes(bool inherit)
		{
			return ReflectionUtils.GetAttributes(this._attributeProvider, null, inherit);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00023D84 File Offset: 0x00021F84
		public IList<Attribute> GetAttributes(Type attributeType, bool inherit)
		{
			return ReflectionUtils.GetAttributes(this._attributeProvider, attributeType, inherit);
		}

		// Token: 0x040002C1 RID: 705
		private readonly object _attributeProvider;
	}
}
