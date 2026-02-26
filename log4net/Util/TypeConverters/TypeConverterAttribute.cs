using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000EC RID: 236
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum | AttributeTargets.Interface)]
	public sealed class TypeConverterAttribute : Attribute
	{
		// Token: 0x0600068C RID: 1676 RVA: 0x0001AAEF File Offset: 0x00018CEF
		public TypeConverterAttribute()
		{
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0001AB01 File Offset: 0x00018D01
		public TypeConverterAttribute(string typeName)
		{
			this.m_typeName = typeName;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001AB1A File Offset: 0x00018D1A
		public TypeConverterAttribute(Type converterType)
		{
			this.m_typeName = SystemInfo.AssemblyQualifiedName(converterType);
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0001AB38 File Offset: 0x00018D38
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x0001AB50 File Offset: 0x00018D50
		public string ConverterTypeName
		{
			get
			{
				return this.m_typeName;
			}
			set
			{
				this.m_typeName = value;
			}
		}

		// Token: 0x04000295 RID: 661
		private string m_typeName = null;
	}
}
