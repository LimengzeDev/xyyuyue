using System;
using System.Collections.Generic;
using System.Dynamic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000048 RID: 72
	internal class DynamicProxy<T>
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x00014376 File Offset: 0x00012576
		public virtual IEnumerable<string> GetDynamicMemberNames(T instance)
		{
			return CollectionUtils.ArrayEmpty<string>();
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001437D File Offset: 0x0001257D
		public virtual bool TryBinaryOperation(T instance, BinaryOperationBinder binder, object arg, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00014384 File Offset: 0x00012584
		public virtual bool TryConvert(T instance, ConvertBinder binder, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001438A File Offset: 0x0001258A
		public virtual bool TryCreateInstance(T instance, CreateInstanceBinder binder, object[] args, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00014391 File Offset: 0x00012591
		public virtual bool TryDeleteIndex(T instance, DeleteIndexBinder binder, object[] indexes)
		{
			return false;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00014394 File Offset: 0x00012594
		public virtual bool TryDeleteMember(T instance, DeleteMemberBinder binder)
		{
			return false;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00014397 File Offset: 0x00012597
		public virtual bool TryGetIndex(T instance, GetIndexBinder binder, object[] indexes, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0001439E File Offset: 0x0001259E
		public virtual bool TryGetMember(T instance, GetMemberBinder binder, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x000143A4 File Offset: 0x000125A4
		public virtual bool TryInvoke(T instance, InvokeBinder binder, object[] args, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x000143AB File Offset: 0x000125AB
		public virtual bool TryInvokeMember(T instance, InvokeMemberBinder binder, object[] args, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x000143B2 File Offset: 0x000125B2
		public virtual bool TrySetIndex(T instance, SetIndexBinder binder, object[] indexes, object value)
		{
			return false;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000143B5 File Offset: 0x000125B5
		public virtual bool TrySetMember(T instance, SetMemberBinder binder, object value)
		{
			return false;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x000143B8 File Offset: 0x000125B8
		public virtual bool TryUnaryOperation(T instance, UnaryOperationBinder binder, out object result)
		{
			result = null;
			return false;
		}
	}
}
