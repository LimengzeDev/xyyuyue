using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200006B RID: 107
	public class CamelCaseNamingStrategy : NamingStrategy
	{
		// Token: 0x060005F7 RID: 1527 RVA: 0x00019B15 File Offset: 0x00017D15
		public CamelCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames)
		{
			base.ProcessDictionaryKeys = processDictionaryKeys;
			base.OverrideSpecifiedNames = overrideSpecifiedNames;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00019B2B File Offset: 0x00017D2B
		public CamelCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames, bool processExtensionDataNames) : this(processDictionaryKeys, overrideSpecifiedNames)
		{
			base.ProcessExtensionDataNames = processExtensionDataNames;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00019B3C File Offset: 0x00017D3C
		public CamelCaseNamingStrategy()
		{
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00019B44 File Offset: 0x00017D44
		protected override string ResolvePropertyName(string name)
		{
			return StringUtils.ToCamelCase(name);
		}
	}
}
