using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000C6 RID: 198
	internal class ArrayMultipleIndexFilter : PathFilter
	{
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0002F0C4 File Offset: 0x0002D2C4
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x0002F0CC File Offset: 0x0002D2CC
		public List<int> Indexes { get; set; }

		// Token: 0x06000BBB RID: 3003 RVA: 0x0002F0D5 File Offset: 0x0002D2D5
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken t in current)
			{
				foreach (int index in this.Indexes)
				{
					JToken tokenIndex = PathFilter.GetTokenIndex(t, errorWhenNoMatch, index);
					if (tokenIndex != null)
					{
						yield return tokenIndex;
					}
				}
				List<int>.Enumerator enumerator2 = default(List<int>.Enumerator);
				t = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
