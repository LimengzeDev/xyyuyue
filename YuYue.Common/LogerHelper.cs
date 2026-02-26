using System;
using System.Reflection;
using log4net;

namespace YuYue.Common
{
	// Token: 0x02000015 RID: 21
	public static class LogerHelper
	{
		// Token: 0x060000AB RID: 171 RVA: 0x00005F00 File Offset: 0x00004100
		public static void Debug(string message)
		{
			LogerHelper.log.Debug(message);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005F0D File Offset: 0x0000410D
		public static void Error(string message)
		{
			LogerHelper.log.Error(message);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005F1A File Offset: 0x0000411A
		public static void Info(string message)
		{
			LogerHelper.log.Info(message);
		}

		// Token: 0x04000056 RID: 86
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
	}
}
