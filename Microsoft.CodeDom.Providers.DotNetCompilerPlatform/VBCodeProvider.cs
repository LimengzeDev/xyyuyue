using System;
using System.CodeDom.Compiler;
using Microsoft.VisualBasic;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x0200000A RID: 10
	public sealed class VBCodeProvider : VBCodeProvider
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00003109 File Offset: 0x00001309
		public VBCodeProvider() : this(null)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003112 File Offset: 0x00001312
		public VBCodeProvider(ICompilerSettings compilerSettings = null)
		{
			this._compilerSettings = ((compilerSettings == null) ? CompilationSettingsHelper.VBC2 : compilerSettings);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000312B File Offset: 0x0000132B
		[Obsolete("Callers should not use the ICodeCompiler interface and should instead use the methods directly on the CodeDomProvider class.")]
		public override ICodeCompiler CreateCompiler()
		{
			return new VBCompiler(this, this._compilerSettings);
		}

		// Token: 0x04000017 RID: 23
		private ICompilerSettings _compilerSettings;
	}
}
