using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000BD RID: 189
	public class JTokenEqualityComparer : IEqualityComparer<JToken>
	{
		// Token: 0x06000B3B RID: 2875 RVA: 0x0002D35A File Offset: 0x0002B55A
		public bool Equals(JToken x, JToken y)
		{
			return JToken.DeepEquals(x, y);
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0002D363 File Offset: 0x0002B563
		public int GetHashCode(JToken obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetDeepHashCode();
		}
	}
}
