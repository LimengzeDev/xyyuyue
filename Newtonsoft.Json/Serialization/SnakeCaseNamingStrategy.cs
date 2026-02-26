using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200009A RID: 154
	public class SnakeCaseNamingStrategy : NamingStrategy
	{
		// Token: 0x0600081D RID: 2077 RVA: 0x00023EBA File Offset: 0x000220BA
		public SnakeCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames)
		{
			base.ProcessDictionaryKeys = processDictionaryKeys;
			base.OverrideSpecifiedNames = overrideSpecifiedNames;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00023ED0 File Offset: 0x000220D0
		public SnakeCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames, bool processExtensionDataNames) : this(processDictionaryKeys, overrideSpecifiedNames)
		{
			base.ProcessExtensionDataNames = processExtensionDataNames;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00023EE1 File Offset: 0x000220E1
		public SnakeCaseNamingStrategy()
		{
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00023EE9 File Offset: 0x000220E9
		protected override string ResolvePropertyName(string name)
		{
			return StringUtils.ToSnakeCase(name);
		}
	}
}
