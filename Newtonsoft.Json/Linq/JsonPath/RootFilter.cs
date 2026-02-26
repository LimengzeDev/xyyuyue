using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000D2 RID: 210
	internal class RootFilter : PathFilter
	{
		// Token: 0x06000C04 RID: 3076 RVA: 0x00030A41 File Offset: 0x0002EC41
		private RootFilter()
		{
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00030A49 File Offset: 0x0002EC49
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			return new JToken[]
			{
				root
			};
		}

		// Token: 0x040003C4 RID: 964
		public static readonly RootFilter Instance = new RootFilter();
	}
}
