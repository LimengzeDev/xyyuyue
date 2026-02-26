using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x0200000C RID: 12
	public abstract class LevelMappingEntry : IOptionHandler
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003BD4 File Offset: 0x00001DD4
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00003BEC File Offset: 0x00001DEC
		public Level Level
		{
			get
			{
				return this.m_level;
			}
			set
			{
				this.m_level = value;
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003BF6 File Offset: 0x00001DF6
		public virtual void ActivateOptions()
		{
		}

		// Token: 0x04000041 RID: 65
		private Level m_level;
	}
}
