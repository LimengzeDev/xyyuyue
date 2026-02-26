using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000D0 RID: 208
	internal class QueryFilter : PathFilter
	{
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x000309D3 File Offset: 0x0002EBD3
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x000309DB File Offset: 0x0002EBDB
		public QueryExpression Expression { get; set; }

		// Token: 0x06000BFE RID: 3070 RVA: 0x000309E4 File Offset: 0x0002EBE4
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken jtoken in current)
			{
				foreach (JToken jtoken2 in ((IEnumerable<JToken>)jtoken))
				{
					if (this.Expression.IsMatch(root, jtoken2))
					{
						yield return jtoken2;
					}
				}
				IEnumerator<JToken> enumerator2 = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
