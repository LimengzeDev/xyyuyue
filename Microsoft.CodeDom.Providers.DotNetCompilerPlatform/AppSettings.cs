using System;
using System.Collections.Specialized;
using System.Web.Configuration;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000002 RID: 2
	internal static class AppSettings
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		private static void LoadSettings(NameValueCollection appSettings)
		{
			if (!bool.TryParse(appSettings["aspnet:DisableProfilingDuringCompilation"], out AppSettings._disableProfilingDuringCompilation))
			{
				AppSettings._disableProfilingDuringCompilation = true;
			}
			AppSettings._roslynCompilerLocation = appSettings["aspnet:RoslynCompilerLocation"];
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002080 File Offset: 0x00000280
		private static void EnsureSettingsLoaded()
		{
			if (AppSettings._settingsInitialized)
			{
				return;
			}
			object @lock = AppSettings._lock;
			lock (@lock)
			{
				if (!AppSettings._settingsInitialized)
				{
					try
					{
						AppSettings.LoadSettings(WebConfigurationManager.AppSettings);
					}
					finally
					{
						AppSettings._settingsInitialized = true;
					}
				}
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020F0 File Offset: 0x000002F0
		public static bool DisableProfilingDuringCompilation
		{
			get
			{
				AppSettings.EnsureSettingsLoaded();
				return AppSettings._disableProfilingDuringCompilation;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020FC File Offset: 0x000002FC
		public static string RoslynCompilerLocation
		{
			get
			{
				AppSettings.EnsureSettingsLoaded();
				return AppSettings._roslynCompilerLocation;
			}
		}

		// Token: 0x04000001 RID: 1
		private static volatile bool _settingsInitialized;

		// Token: 0x04000002 RID: 2
		private static object _lock = new object();

		// Token: 0x04000003 RID: 3
		private static bool _disableProfilingDuringCompilation = true;

		// Token: 0x04000004 RID: 4
		private static string _roslynCompilerLocation = string.Empty;
	}
}
