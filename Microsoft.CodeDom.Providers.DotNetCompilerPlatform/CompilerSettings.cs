using System;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000006 RID: 6
	internal sealed class CompilerSettings : ICompilerSettings
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00002F7C File Offset: 0x0000117C
		public CompilerSettings(string compilerFullPath, int compilerServerTimeToLive)
		{
			if (string.IsNullOrEmpty(compilerFullPath))
			{
				throw new ArgumentNullException("compilerFullPath");
			}
			this._compilerFullPath = compilerFullPath;
			this._compilerServerTimeToLive = compilerServerTimeToLive;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002FA5 File Offset: 0x000011A5
		string ICompilerSettings.CompilerFullPath
		{
			get
			{
				return this._compilerFullPath;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002FAD File Offset: 0x000011AD
		int ICompilerSettings.CompilerServerTimeToLive
		{
			get
			{
				return this._compilerServerTimeToLive;
			}
		}

		// Token: 0x0400000D RID: 13
		private readonly string _compilerFullPath;

		// Token: 0x0400000E RID: 14
		private readonly int _compilerServerTimeToLive;
	}
}
