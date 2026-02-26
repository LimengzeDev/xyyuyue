using System;
using System.CodeDom.Compiler;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000008 RID: 8
	internal static class CompilationUtil
	{
		// Token: 0x06000030 RID: 48 RVA: 0x000030E0 File Offset: 0x000012E0
		internal static void PrependCompilerOption(CompilerParameters compilParams, string compilerOptions)
		{
			if (compilParams.CompilerOptions == null)
			{
				compilParams.CompilerOptions = compilerOptions;
				return;
			}
			compilParams.CompilerOptions = compilerOptions + " " + compilParams.CompilerOptions;
		}
	}
}
