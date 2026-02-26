using System;
using System.Dynamic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004C RID: 76
	internal class NoThrowGetBinderMember : GetMemberBinder
	{
		// Token: 0x060004F6 RID: 1270 RVA: 0x00015678 File Offset: 0x00013878
		public NoThrowGetBinderMember(GetMemberBinder innerBinder) : base(innerBinder.Name, innerBinder.IgnoreCase)
		{
			this._innerBinder = innerBinder;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00015694 File Offset: 0x00013894
		public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
		{
			DynamicMetaObject dynamicMetaObject = this._innerBinder.Bind(target, CollectionUtils.ArrayEmpty<DynamicMetaObject>());
			return new DynamicMetaObject(new NoThrowExpressionVisitor().Visit(dynamicMetaObject.Expression), dynamicMetaObject.Restrictions);
		}

		// Token: 0x040001B9 RID: 441
		private readonly GetMemberBinder _innerBinder;
	}
}
