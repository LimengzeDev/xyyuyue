using System;
using log4net.Core;
using log4net.Plugin;
using log4net.Util;

namespace log4net.Config
{
	// Token: 0x02000052 RID: 82
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[Serializable]
	public sealed class PluginAttribute : Attribute, IPluginFactory
	{
		// Token: 0x0600029F RID: 671 RVA: 0x0000B717 File Offset: 0x00009917
		public PluginAttribute(string typeName)
		{
			this.m_typeName = typeName;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000B737 File Offset: 0x00009937
		public PluginAttribute(Type type)
		{
			this.m_type = type;
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000B758 File Offset: 0x00009958
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000B770 File Offset: 0x00009970
		public Type Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000B77C File Offset: 0x0000997C
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000B794 File Offset: 0x00009994
		public string TypeName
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

		// Token: 0x060002A5 RID: 677 RVA: 0x0000B7A0 File Offset: 0x000099A0
		public IPlugin CreatePlugin()
		{
			Type type = this.m_type;
			if (this.m_type == null)
			{
				type = SystemInfo.GetTypeFromString(this.m_typeName, true, true);
			}
			if (!typeof(IPlugin).IsAssignableFrom(type))
			{
				throw new LogException("Plugin type [" + type.FullName + "] does not implement the log4net.IPlugin interface");
			}
			return (IPlugin)Activator.CreateInstance(type);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000B81C File Offset: 0x00009A1C
		public override string ToString()
		{
			string result;
			if (this.m_type != null)
			{
				result = "PluginAttribute[Type=" + this.m_type.FullName + "]";
			}
			else
			{
				result = "PluginAttribute[Type=" + this.m_typeName + "]";
			}
			return result;
		}

		// Token: 0x0400014B RID: 331
		private string m_typeName = null;

		// Token: 0x0400014C RID: 332
		private Type m_type = null;
	}
}
