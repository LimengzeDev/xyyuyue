using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000007 RID: 7
	internal static class CompilationSettingsHelper
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00002FB8 File Offset: 0x000011B8
		static CompilationSettingsHelper()
		{
			int compilerServerTimeToLive = 10;
			string environmentVariable = Environment.GetEnvironmentVariable("DEV_ENVIRONMENT", EnvironmentVariableTarget.Process);
			string environmentVariable2 = Environment.GetEnvironmentVariable("IN_DEBUG_MODE", EnvironmentVariableTarget.Process);
			string environmentVariable3 = Environment.GetEnvironmentVariable("VBCSCOMPILER_TTL", EnvironmentVariableTarget.Process);
			bool isDebuggerAttached = CompilationSettingsHelper.IsDebuggerAttached;
			int num;
			if (int.TryParse(environmentVariable3, out num))
			{
				compilerServerTimeToLive = num;
			}
			else if (!string.IsNullOrEmpty(environmentVariable) || !string.IsNullOrEmpty(environmentVariable2) || isDebuggerAttached)
			{
				compilerServerTimeToLive = 900;
			}
			string text = Environment.GetEnvironmentVariable("ROSLYN_COMPILER_LOCATION", EnvironmentVariableTarget.Process);
			if (string.IsNullOrEmpty(text))
			{
				text = AppSettings.RoslynCompilerLocation;
			}
			if (!string.IsNullOrEmpty(text))
			{
				CompilationSettingsHelper._csc = new CompilerSettings(text + "\\csc.exe", compilerServerTimeToLive);
				CompilationSettingsHelper._vb = new CompilerSettings(text + "\\vbc.exe", compilerServerTimeToLive);
			}
			else
			{
				CompilationSettingsHelper._csc = new CompilerSettings(CompilationSettingsHelper.CompilerFullPath("bin\\roslyn\\csc.exe"), compilerServerTimeToLive);
				CompilationSettingsHelper._vb = new CompilerSettings(CompilationSettingsHelper.CompilerFullPath("bin\\roslyn\\vbc.exe"), compilerServerTimeToLive);
			}
			if (isDebuggerAttached)
			{
				Environment.SetEnvironmentVariable("IN_DEBUG_MODE", "1", EnvironmentVariableTarget.Process);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000030B0 File Offset: 0x000012B0
		public static ICompilerSettings CSC2
		{
			get
			{
				return CompilationSettingsHelper._csc;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000030B7 File Offset: 0x000012B7
		public static ICompilerSettings VBC2
		{
			get
			{
				return CompilationSettingsHelper._vb;
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000030BE File Offset: 0x000012BE
		private static string CompilerFullPath(string relativePath)
		{
			return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000030D0 File Offset: 0x000012D0
		private static bool IsDebuggerAttached
		{
			get
			{
				return CompilationSettingsHelper.IsDebuggerPresent() || Debugger.IsAttached;
			}
		}

		// Token: 0x0600002F RID: 47
		[DllImport("kernel32.dll")]
		private static extern bool IsDebuggerPresent();

		// Token: 0x0400000F RID: 15
		private const int DefaultCompilerServerTTL = 10;

		// Token: 0x04000010 RID: 16
		private const int DefaultCompilerServerTTLInDevEnvironment = 900;

		// Token: 0x04000011 RID: 17
		private const string DevEnvironmentVariableName = "DEV_ENVIRONMENT";

		// Token: 0x04000012 RID: 18
		private const string DebuggerAttachedEnvironmentVariable = "IN_DEBUG_MODE";

		// Token: 0x04000013 RID: 19
		private const string CustomTTLEnvironmentVariableName = "VBCSCOMPILER_TTL";

		// Token: 0x04000014 RID: 20
		private const string CustomRoslynCompilerLocation = "ROSLYN_COMPILER_LOCATION";

		// Token: 0x04000015 RID: 21
		private static ICompilerSettings _csc;

		// Token: 0x04000016 RID: 22
		private static ICompilerSettings _vb;
	}
}
