using System;

namespace log4net
{
	// Token: 0x0200011B RID: 283
	public sealed class AssemblyInfo
	{
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x00020874 File Offset: 0x0001EA74
		public static string Info
		{
			get
			{
				return string.Format("Apache log4net version {0} compiled for {1}{2} {3}", new object[]
				{
					"1.2.13",
					".NET Framework",
					string.Empty,
					4.0m
				});
			}
		}

		// Token: 0x04000306 RID: 774
		public const string Version = "1.2.13";

		// Token: 0x04000307 RID: 775
		public const decimal TargetFrameworkVersion = 4.0m;

		// Token: 0x04000308 RID: 776
		public const string TargetFramework = ".NET Framework";

		// Token: 0x04000309 RID: 777
		public const bool ClientProfile = false;
	}
}
