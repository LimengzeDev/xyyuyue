using System;
using System.Collections.Generic;
using System.Reflection;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000068 RID: 104
	internal static class TypeExtensions
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x0001996E File Offset: 0x00017B6E
		public static MethodInfo Method(this Delegate d)
		{
			return d.Method;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00019976 File Offset: 0x00017B76
		public static MemberTypes MemberType(this MemberInfo memberInfo)
		{
			return memberInfo.MemberType;
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001997E File Offset: 0x00017B7E
		public static bool ContainsGenericParameters(this Type type)
		{
			return type.ContainsGenericParameters;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00019986 File Offset: 0x00017B86
		public static bool IsInterface(this Type type)
		{
			return type.IsInterface;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001998E File Offset: 0x00017B8E
		public static bool IsGenericType(this Type type)
		{
			return type.IsGenericType;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00019996 File Offset: 0x00017B96
		public static bool IsGenericTypeDefinition(this Type type)
		{
			return type.IsGenericTypeDefinition;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001999E File Offset: 0x00017B9E
		public static Type BaseType(this Type type)
		{
			return type.BaseType;
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x000199A6 File Offset: 0x00017BA6
		public static Assembly Assembly(this Type type)
		{
			return type.Assembly;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x000199AE File Offset: 0x00017BAE
		public static bool IsEnum(this Type type)
		{
			return type.IsEnum;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000199B6 File Offset: 0x00017BB6
		public static bool IsClass(this Type type)
		{
			return type.IsClass;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x000199BE File Offset: 0x00017BBE
		public static bool IsSealed(this Type type)
		{
			return type.IsSealed;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x000199C6 File Offset: 0x00017BC6
		public static bool IsAbstract(this Type type)
		{
			return type.IsAbstract;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000199CE File Offset: 0x00017BCE
		public static bool IsVisible(this Type type)
		{
			return type.IsVisible;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x000199D6 File Offset: 0x00017BD6
		public static bool IsValueType(this Type type)
		{
			return type.IsValueType;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x000199DE File Offset: 0x00017BDE
		public static bool IsPrimitive(this Type type)
		{
			return type.IsPrimitive;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000199E8 File Offset: 0x00017BE8
		public static bool AssignableToTypeName(this Type type, string fullTypeName, bool searchInterfaces, out Type match)
		{
			Type type2 = type;
			while (type2 != null)
			{
				if (string.Equals(type2.FullName, fullTypeName, StringComparison.Ordinal))
				{
					match = type2;
					return true;
				}
				type2 = type2.BaseType();
			}
			if (searchInterfaces)
			{
				Type[] interfaces = type.GetInterfaces();
				for (int i = 0; i < interfaces.Length; i++)
				{
					if (string.Equals(interfaces[i].Name, fullTypeName, StringComparison.Ordinal))
					{
						match = type;
						return true;
					}
				}
			}
			match = null;
			return false;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00019A50 File Offset: 0x00017C50
		public static bool AssignableToTypeName(this Type type, string fullTypeName, bool searchInterfaces)
		{
			Type type2;
			return type.AssignableToTypeName(fullTypeName, searchInterfaces, out type2);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00019A68 File Offset: 0x00017C68
		public static bool ImplementInterface(this Type type, Type interfaceType)
		{
			Type type2 = type;
			while (type2 != null)
			{
				foreach (Type type3 in ((IEnumerable<Type>)type2.GetInterfaces()))
				{
					if (type3 == interfaceType || (type3 != null && type3.ImplementInterface(interfaceType)))
					{
						return true;
					}
				}
				type2 = type2.BaseType();
			}
			return false;
		}
	}
}
