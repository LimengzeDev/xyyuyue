using System;
using log4net.Core;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000D0 RID: 208
	public class RootLogger : Logger
	{
		// Token: 0x0600061E RID: 1566 RVA: 0x00017D57 File Offset: 0x00015F57
		public RootLogger(Level level) : base("root")
		{
			this.Level = level;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00017D70 File Offset: 0x00015F70
		public override Level EffectiveLevel
		{
			get
			{
				return base.Level;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00017D88 File Offset: 0x00015F88
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x00017DA0 File Offset: 0x00015FA0
		public override Level Level
		{
			get
			{
				return base.Level;
			}
			set
			{
				if (value == null)
				{
					LogLog.Error(RootLogger.declaringType, "You have tried to set a null level to root.", new LogException());
				}
				else
				{
					base.Level = value;
				}
			}
		}

		// Token: 0x04000268 RID: 616
		private static readonly Type declaringType = typeof(RootLogger);
	}
}
