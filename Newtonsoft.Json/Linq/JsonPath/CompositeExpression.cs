using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000CE RID: 206
	internal class CompositeExpression : QueryExpression
	{
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x000304BE File Offset: 0x0002E6BE
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x000304C6 File Offset: 0x0002E6C6
		public List<QueryExpression> Expressions { get; set; }

		// Token: 0x06000BEF RID: 3055 RVA: 0x000304CF File Offset: 0x0002E6CF
		public CompositeExpression()
		{
			this.Expressions = new List<QueryExpression>();
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x000304E4 File Offset: 0x0002E6E4
		public override bool IsMatch(JToken root, JToken t)
		{
			QueryOperator @operator = base.Operator;
			if (@operator == QueryOperator.And)
			{
				using (List<QueryExpression>.Enumerator enumerator = this.Expressions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator.Current.IsMatch(root, t))
						{
							return false;
						}
					}
				}
				return true;
			}
			if (@operator != QueryOperator.Or)
			{
				throw new ArgumentOutOfRangeException();
			}
			using (List<QueryExpression>.Enumerator enumerator = this.Expressions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsMatch(root, t))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
