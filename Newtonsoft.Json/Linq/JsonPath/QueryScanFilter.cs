using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000D1 RID: 209
	internal class QueryScanFilter : PathFilter
	{
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00030A0A File Offset: 0x0002EC0A
		// (set) Token: 0x06000C01 RID: 3073 RVA: 0x00030A12 File Offset: 0x0002EC12
		public QueryExpression Expression { get; set; }

		// Token: 0x06000C02 RID: 3074 RVA: 0x00030A1B File Offset: 0x0002EC1B
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken jtoken in current)
			{
				JContainer jcontainer;
				if ((jcontainer = (jtoken as JContainer)) != null)
				{
					foreach (JToken jtoken2 in jcontainer.DescendantsAndSelf())
					{
						if (this.Expression.IsMatch(root, jtoken2))
						{
							yield return jtoken2;
						}
					}
					IEnumerator<JToken> enumerator2 = null;
				}
				else if (this.Expression.IsMatch(root, jtoken))
				{
					yield return jtoken;
				}
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
