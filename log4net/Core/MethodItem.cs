using System;
using System.Collections;
using System.Reflection;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000072 RID: 114
	[Serializable]
	public class MethodItem
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x000114E4 File Offset: 0x0000F6E4
		public MethodItem()
		{
			this.m_name = "?";
			this.m_parameters = new string[0];
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00011506 File Offset: 0x0000F706
		public MethodItem(string name) : this()
		{
			this.m_name = name;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00011518 File Offset: 0x0000F718
		public MethodItem(string name, string[] parameters) : this(name)
		{
			this.m_parameters = parameters;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001152B File Offset: 0x0000F72B
		public MethodItem(MethodBase methodBase) : this(methodBase.Name, MethodItem.GetMethodParameterNames(methodBase))
		{
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00011544 File Offset: 0x0000F744
		private static string[] GetMethodParameterNames(MethodBase methodBase)
		{
			ArrayList arrayList = new ArrayList();
			try
			{
				ParameterInfo[] parameters = methodBase.GetParameters();
				int upperBound = parameters.GetUpperBound(0);
				for (int i = 0; i <= upperBound; i++)
				{
					arrayList.Add(parameters[i].ParameterType + " " + parameters[i].Name);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(MethodItem.declaringType, "An exception ocurred while retreiving method parameters.", exception);
			}
			return (string[])arrayList.ToArray(typeof(string));
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x000115E8 File Offset: 0x0000F7E8
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00011600 File Offset: 0x0000F800
		public string[] Parameters
		{
			get
			{
				return this.m_parameters;
			}
		}

		// Token: 0x040001C5 RID: 453
		private const string NA = "?";

		// Token: 0x040001C6 RID: 454
		private readonly string m_name;

		// Token: 0x040001C7 RID: 455
		private readonly string[] m_parameters;

		// Token: 0x040001C8 RID: 456
		private static readonly Type declaringType = typeof(MethodItem);
	}
}
