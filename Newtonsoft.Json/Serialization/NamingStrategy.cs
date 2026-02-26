using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000094 RID: 148
	public abstract class NamingStrategy
	{
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x00023CDC File Offset: 0x00021EDC
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x00023CE4 File Offset: 0x00021EE4
		public bool ProcessDictionaryKeys { get; set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x00023CED File Offset: 0x00021EED
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x00023CF5 File Offset: 0x00021EF5
		public bool ProcessExtensionDataNames { get; set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x00023CFE File Offset: 0x00021EFE
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x00023D06 File Offset: 0x00021F06
		public bool OverrideSpecifiedNames { get; set; }

		// Token: 0x0600080A RID: 2058 RVA: 0x00023D0F File Offset: 0x00021F0F
		public virtual string GetPropertyName(string name, bool hasSpecifiedName)
		{
			if (hasSpecifiedName && !this.OverrideSpecifiedNames)
			{
				return name;
			}
			return this.ResolvePropertyName(name);
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00023D25 File Offset: 0x00021F25
		public virtual string GetExtensionDataName(string name)
		{
			if (!this.ProcessExtensionDataNames)
			{
				return name;
			}
			return this.ResolvePropertyName(name);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00023D38 File Offset: 0x00021F38
		public virtual string GetDictionaryKey(string key)
		{
			if (!this.ProcessDictionaryKeys)
			{
				return key;
			}
			return this.ResolvePropertyName(key);
		}

		// Token: 0x0600080D RID: 2061
		protected abstract string ResolvePropertyName(string name);
	}
}
