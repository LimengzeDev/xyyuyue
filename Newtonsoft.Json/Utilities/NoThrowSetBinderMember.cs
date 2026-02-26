using System;
using System.Dynamic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004D RID: 77
	internal class NoThrowSetBinderMember : SetMemberBinder
	{
		// Token: 0x060004F8 RID: 1272 RVA: 0x000156CE File Offset: 0x000138CE
		public NoThrowSetBinderMember(SetMemberBinder innerBinder) : base(innerBinder.Name, innerBinder.IgnoreCase)
		{
			this._innerBinder = innerBinder;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000156EC File Offset: 0x000138EC
		public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion)
		{
			DynamicMetaObject dynamicMetaObject = this._innerBinder.Bind(target, new DynamicMetaObject[]
			{
				value
			});
			return new DynamicMetaObject(new NoThrowExpressionVisitor().Visit(dynamicMetaObject.Expression), dynamicMetaObject.Restrictions);
		}

		// Token: 0x040001BA RID: 442
		private readonly SetMemberBinder _innerBinder;
	}
}
