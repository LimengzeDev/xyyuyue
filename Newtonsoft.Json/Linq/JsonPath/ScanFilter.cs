using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000D3 RID: 211
	internal class ScanFilter : PathFilter
	{
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x00030A61 File Offset: 0x0002EC61
		// (set) Token: 0x06000C08 RID: 3080 RVA: 0x00030A69 File Offset: 0x0002EC69
		public string Name { get; set; }

		// Token: 0x06000C09 RID: 3081 RVA: 0x00030A72 File Offset: 0x0002EC72
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken c in current)
			{
				if (this.Name == null)
				{
					yield return c;
				}
				JToken value = c;
				for (;;)
				{
					JContainer container = value as JContainer;
					value = PathFilter.GetNextScanValue(c, container, value);
					if (value == null)
					{
						break;
					}
					JProperty jproperty;
					if ((jproperty = (value as JProperty)) != null)
					{
						if (jproperty.Name == this.Name)
						{
							yield return jproperty.Value;
						}
					}
					else if (this.Name == null)
					{
						yield return value;
					}
				}
				value = null;
				c = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
