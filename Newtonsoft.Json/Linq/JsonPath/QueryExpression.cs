using System;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000CD RID: 205
	internal abstract class QueryExpression
	{
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x000304A5 File Offset: 0x0002E6A5
		// (set) Token: 0x06000BEA RID: 3050 RVA: 0x000304AD File Offset: 0x0002E6AD
		public QueryOperator Operator { get; set; }

		// Token: 0x06000BEB RID: 3051
		public abstract bool IsMatch(JToken root, JToken t);
	}
}
