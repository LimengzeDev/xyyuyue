using System;
using System.CodeDom.Compiler;
using Microsoft.CSharp;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000005 RID: 5
	public sealed class CSharpCodeProvider : CSharpCodeProvider
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00002F4C File Offset: 0x0000114C
		public CSharpCodeProvider() : this(null)
		{
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002F55 File Offset: 0x00001155
		public CSharpCodeProvider(ICompilerSettings compilerSettings = null)
		{
			this._compilerSettings = ((compilerSettings == null) ? CompilationSettingsHelper.CSC2 : compilerSettings);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002F6E File Offset: 0x0000116E
		[Obsolete("Callers should not use the ICodeCompiler interface and should instead use the methods directly on the CodeDomProvider class.")]
		public override ICodeCompiler CreateCompiler()
		{
			return new CSharpCompiler(this, this._compilerSettings);
		}

		// Token: 0x0400000C RID: 12
		private ICompilerSettings _compilerSettings;
	}
}
