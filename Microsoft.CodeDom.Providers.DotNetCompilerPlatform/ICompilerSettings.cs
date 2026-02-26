using System;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000009 RID: 9
	public interface ICompilerSettings
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000031 RID: 49
		string CompilerFullPath { get; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000032 RID: 50
		int CompilerServerTimeToLive { get; }
	}
}
