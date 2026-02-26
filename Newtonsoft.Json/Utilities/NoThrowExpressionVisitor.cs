using System;
using System.Linq.Expressions;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004E RID: 78
	internal class NoThrowExpressionVisitor : ExpressionVisitor
	{
		// Token: 0x060004FA RID: 1274 RVA: 0x0001572B File Offset: 0x0001392B
		protected override Expression VisitConditional(ConditionalExpression node)
		{
			if (node.IfFalse.NodeType == ExpressionType.Throw)
			{
				return Expression.Condition(node.Test, node.IfTrue, Expression.Constant(NoThrowExpressionVisitor.ErrorResult));
			}
			return base.VisitConditional(node);
		}

		// Token: 0x040001BB RID: 443
		internal static readonly object ErrorResult = new object();
	}
}
