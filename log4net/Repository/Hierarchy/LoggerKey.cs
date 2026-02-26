using System;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000CE RID: 206
	internal sealed class LoggerKey
	{
		// Token: 0x0600061A RID: 1562 RVA: 0x00017CC5 File Offset: 0x00015EC5
		internal LoggerKey(string name)
		{
			this.m_name = string.Intern(name);
			this.m_hashCache = name.GetHashCode();
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00017CE8 File Offset: 0x00015EE8
		public override int GetHashCode()
		{
			return this.m_hashCache;
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00017D00 File Offset: 0x00015F00
		public override bool Equals(object obj)
		{
			bool result;
			if (this == obj)
			{
				result = true;
			}
			else
			{
				LoggerKey loggerKey = obj as LoggerKey;
				result = (loggerKey != null && this.m_name == loggerKey.m_name);
			}
			return result;
		}

		// Token: 0x04000266 RID: 614
		private readonly string m_name;

		// Token: 0x04000267 RID: 615
		private readonly int m_hashCache;
	}
}
