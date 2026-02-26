using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000D4 RID: 212
	internal class ScanMultipleFilter : PathFilter
	{
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x00030A91 File Offset: 0x0002EC91
		// (set) Token: 0x06000C0C RID: 3084 RVA: 0x00030A99 File Offset: 0x0002EC99
		public List<string> Names { get; set; }

		// Token: 0x06000C0D RID: 3085 RVA: 0x00030AA2 File Offset: 0x0002ECA2
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken c in current)
			{
				JToken value = c;
				for (;;)
				{
					JContainer container = value as JContainer;
					value = PathFilter.GetNextScanValue(c, container, value);
					if (value == null)
					{
						break;
					}
					JProperty property;
					if ((property = (value as JProperty)) != null)
					{
						foreach (string b in this.Names)
						{
							if (property.Name == b)
							{
								yield return property.Value;
							}
						}
						List<string>.Enumerator enumerator2 = default(List<string>.Enumerator);
					}
					property = null;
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
